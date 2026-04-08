using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.DTOs.Tables;

namespace Restaurant.Client.Features.Sales;

public class VentasForm : Form
{
    private readonly IApiService      _apiService;
    private readonly SessionContext   _session;
    private readonly PdfReportService _pdfService;

    // ── Estado de selección ──────────────────────────────────────────────────
    /// <summary>Mesa actualmente seleccionada por el usuario.</summary>
    private TableResponseDto? _mesaSeleccionada;

    /// <summary>ID del pedido activo cargado para la mesa seleccionada.</summary>
    private uint? _pedidoActivoId;

    /// <summary>Botón de mesa actualmente resaltado.</summary>
    private Button? _btnMesaActiva;

    // ── Controles UI ─────────────────────────────────────────────────────────
    private Panel        _panelMesas  = null!;
    private DataGridView _tabla       = null!;
    private Label        _lblMesaInfo = null!;
    private Label        _lblSubtotal = null!, _lblITBIS = null!, _lblPropina = null!, _lblTotal = null!;
    private TextBox      _txtBuscar   = null!;
    private Button       _btnBuscar   = null!;
    private Button       _btnPreCuenta = null!, _btnCocina = null!, _btnFacturar = null!;

    // ── Columna oculta para ProductId ────────────────────────────────────────
    private const string COL_PRODUCT_ID = "ProductId";
    private const string COL_NUM        = "#";
    private const string COL_PRODUCTO   = "Producto";
    private const string COL_PRECIO     = "Precio";
    private const string COL_CANT       = "Cant";
    private const string COL_TOTAL      = "Total";

    // ── Constructor ──────────────────────────────────────────────────────────

    public VentasForm(IApiService apiService, SessionContext session, PdfReportService pdfService)
    {
        _apiService = apiService;
        _session    = session;
        _pdfService = pdfService;

        this.Text      = "Ventas — Comanda";
        this.Size      = new Size(1200, 700);
        this.BackColor = Color.FromArgb(240, 240, 240);

        CrearUI();
        CargarMesas();
    }

    // ── Carga de Mesas desde API ─────────────────────────────────────────────

    private async void CargarMesas()
    {
        try
        {
            var mesas = await _apiService.GetAllTablesAsync();

            _panelMesas.Controls.Clear();

            int x = 10, y = 10, i = 0;
            foreach (var mesa in mesas)
            {
                bool ocupada = mesa.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase);

                Button btn = new Button();
                btn.Text      = ocupada ? $"{mesa.Name}\n●" : mesa.Name;
                btn.BackColor = ocupada ? Color.FromArgb(255, 140, 100) : Color.FromArgb(180, 220, 180);
                btn.ForeColor = Color.Black;
                btn.Size      = new Size(78, 78);
                btn.Location  = new Point(x, y);
                btn.Tag       = mesa; // Tag stores the full TableResponseDto

                // Both available AND occupied tables are selectable
                btn.Click += (s, e) => SeleccionarMesa((TableResponseDto)((Button)s!).Tag!, (Button)s!);

                _panelMesas.Controls.Add(btn);

                i++;
                x += 88;
                if (i % 3 == 0) { x = 10; y += 88; }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error cargando mesas: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Selección de Mesa ────────────────────────────────────────────────────

    private async void SeleccionarMesa(TableResponseDto mesa, Button btn)
    {
        bool esOcupada = mesa.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase);

        // Si ya hay items NO guardados en la tabla y se cambia de mesa, confirmar
        // Solo aplica si la mesa anterior era distinta y estaba disponible (items sin guardar)
        bool mesaAnteriorDisponible = _mesaSeleccionada != null &&
            !_mesaSeleccionada.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase);

        if (_mesaSeleccionada != null && _mesaSeleccionada.Id != mesa.Id &&
            _tabla.Rows.Count > 0 && mesaAnteriorDisponible)
        {
            var confirm = MessageBox.Show(
                "Hay productos en la comanda actual. ¿Desea cambiar de mesa y descartar los cambios no guardados?",
                "Cambiar de Mesa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;
        }

        // Quitar resaltado del botón anterior
        if (_btnMesaActiva != null && _btnMesaActiva != btn)
        {
            var mesaAnterior = (TableResponseDto)_btnMesaActiva.Tag!;
            bool ocupadaAnterior = mesaAnterior.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase);
            _btnMesaActiva.BackColor = ocupadaAnterior
                ? Color.FromArgb(255, 140, 100)
                : Color.FromArgb(180, 220, 180);
            _btnMesaActiva.ForeColor = Color.Black;
            _btnMesaActiva.FlatStyle = FlatStyle.Standard;
        }

        // Establecer estado
        _mesaSeleccionada = mesa;
        _btnMesaActiva    = btn;
        _pedidoActivoId   = null;

        // Resaltar botón seleccionado
        btn.BackColor = Color.FromArgb(30, 120, 200);
        btn.ForeColor = Color.White;

        // Limpiar tabla antes de cargar el nuevo estado
        LimpiarComanda();

        if (esOcupada)
        {
            // ── Mesa ocupada: cargar productos del pedido activo desde la API ──
            _lblMesaInfo.Text = $"Mesa: {mesa.Name}  |  Ocupada  —  Cargando pedido...";
            _btnPreCuenta.Enabled = false;
            _btnFacturar.Enabled  = false;
            _btnCocina.Enabled    = false;

            try
            {
                var preCuenta = await _apiService.GetPreCuentaAsync(mesa.Id);

                if (preCuenta != null)
                {
                    _pedidoActivoId = preCuenta.OrderId;

                    // Poblar la tabla con los ítems del pedido activo
                    int rowNum = 1;
                    foreach (var detalle in preCuenta.Details)
                    {
                        _tabla.Rows.Add(
                            (uint)0,               // ProductId desconocido (ya está en servidor)
                            rowNum++,
                            detalle.ProductName,
                            detalle.Price,
                            (int)detalle.Quantity,
                            detalle.SubTotal
                        );
                    }

                    ActualizarTotales();
                    _lblMesaInfo.Text = $"Mesa: {mesa.Name}  |  Ocupada  |  Orden #{preCuenta.OrderId}  —  {preCuenta.Details.Count} ítem(s)";
                }
                else
                {
                    _lblMesaInfo.Text = $"Mesa: {mesa.Name}  |  Ocupada  (sin pedido activo registrado)";
                }
            }
            catch (Exception ex)
            {
                _lblMesaInfo.Text = $"Mesa: {mesa.Name}  |  Error cargando pedido: {ex.Message}";
            }
        }
        else
        {
            // ── Mesa disponible: tabla vacía lista para nueva comanda ──
            _lblMesaInfo.Text = $"Mesa: {mesa.Name}  |  Disponible  —  Agregue productos";
        }

        ActualizarBotones();
    }

    // ── Construcción de UI ───────────────────────────────────────────────────

    private void CrearUI()
    {
        // ===== PANEL MESAS =====
        _panelMesas = new Panel
        {
            Location    = new Point(10, 10),
            Size        = new Size(280, 600),
            BorderStyle = BorderStyle.FixedSingle,
            AutoScroll  = true
        };

        Label lblTituloMesas = new Label
        {
            Text      = "MESAS",
            Location  = new Point(0, 0),
            Size      = new Size(280, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            BackColor = Color.FromArgb(50, 50, 80),
            ForeColor = Color.White
        };

        Label lblCargando = new Label
        {
            Text     = "Cargando mesas...",
            Location = new Point(60, 250),
            AutoSize = true
        };

        _panelMesas.Controls.Add(lblTituloMesas);
        _panelMesas.Controls.Add(lblCargando);
        this.Controls.Add(_panelMesas);

        // ===== MESA INFO LABEL =====
        _lblMesaInfo = new Label
        {
            Text      = "Seleccione una mesa para comenzar",
            Location  = new Point(300, 10),
            Size      = new Size(870, 24),
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 80)
        };
        this.Controls.Add(_lblMesaInfo);

        // ===== BUSCAR PRODUCTO =====
        Label lblBuscar = new Label
        {
            Text     = "Código de Producto:",
            Location = new Point(300, 44),
            AutoSize = true
        };
        this.Controls.Add(lblBuscar);

        _txtBuscar = new TextBox
        {
            Location = new Point(420, 40),
            Width    = 180
        };
        _txtBuscar.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) BuscarProducto(s!, e);
        };
        this.Controls.Add(_txtBuscar);

        _btnBuscar = new Button
        {
            Text     = "Agregar",
            Location = new Point(610, 38),
            Width    = 90
        };
        _btnBuscar.Click += BuscarProducto;
        this.Controls.Add(_btnBuscar);

        // ===== TABLA =====
        _tabla = new DataGridView
        {
            Location            = new Point(300, 70),
            Size                = new Size(870, 340),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows  = false,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect         = false
        };

        _tabla.Columns.Add(COL_PRODUCT_ID, "ProductId");
        _tabla.Columns[COL_PRODUCT_ID].Visible = false; // Hidden column

        _tabla.Columns.Add(COL_NUM,      "#");
        _tabla.Columns.Add(COL_PRODUCTO, "Producto");
        _tabla.Columns.Add(COL_PRECIO,   "Precio Unit.");
        _tabla.Columns.Add(COL_CANT,     "Cant.");
        _tabla.Columns.Add(COL_TOTAL,    "Total");

        // Allow editing quantity
        _tabla.Columns[COL_CANT].ReadOnly = false;
        foreach (DataGridViewColumn col in _tabla.Columns)
            if (col.Name != COL_CANT) col.ReadOnly = true;

        _tabla.CellValueChanged += (s, e) =>
        {
            if (e.RowIndex >= 0 && _tabla.Columns[e.ColumnIndex].Name == COL_CANT)
                RecalcularFila(e.RowIndex);
        };

        this.Controls.Add(_tabla);

        // ===== BOTÓN QUITAR =====
        Button btnQuitar = new Button
        {
            Text     = "Quitar Seleccionado",
            Location = new Point(300, 420),
            Size     = new Size(160, 30)
        };
        btnQuitar.Click += QuitarItem;
        this.Controls.Add(btnQuitar);

        // ===== TOTALES =====
        int tx = 950, ty = 420;
        _lblSubtotal = new Label { Location = new Point(tx, ty),      AutoSize = true };
        _lblITBIS    = new Label { Location = new Point(tx, ty + 26), AutoSize = true };
        _lblPropina  = new Label { Location = new Point(tx, ty + 52), AutoSize = true };
        _lblTotal    = new Label
        {
            Location = new Point(tx, ty + 84),
            AutoSize = true,
            Font     = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        this.Controls.AddRange(new Control[] { _lblSubtotal, _lblITBIS, _lblPropina, _lblTotal });

        // ===== BOTONES DE ACCIÓN =====
        _btnPreCuenta = new Button
        {
            Text     = "Pre-Cuenta",
            Size     = new Size(160, 45),
            Location = new Point(300, 570),
            Enabled  = false
        };
        _btnPreCuenta.Click += BtnPreCuenta_Click;

        _btnCocina = new Button
        {
            Text     = "Enviar Cocina",
            Size     = new Size(160, 45),
            Location = new Point(475, 570),
            Enabled  = false
        };
        _btnCocina.Click += BtnCocina_Click;

        _btnFacturar = new Button
        {
            Text     = "Facturar",
            Size     = new Size(160, 45),
            Location = new Point(650, 570),
            Enabled  = false
        };
        _btnFacturar.Click += BtnFacturar_Click;

        this.Controls.AddRange(new Control[] { _btnPreCuenta, _btnCocina, _btnFacturar });

        ActualizarTotales();
    }

    // ── Activar/Desactivar Botones según Estado ──────────────────────────────

    private void ActualizarBotones()
    {
        bool hayMesa    = _mesaSeleccionada != null;
        bool mesaOcupada = hayMesa && _mesaSeleccionada!.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase);
        bool hayItems   = _tabla.Rows.Count > 0;

        // Pre-Cuenta: mesa debe estar ocupada (pedido activo en servidor)
        _btnPreCuenta.Enabled = mesaOcupada;

        // Enviar a Cocina: mesa disponible con items, o mesa ocupada con items nuevos
        _btnCocina.Enabled = hayMesa && hayItems;

        // Facturar: mesa ocupada (tiene pedido activo)
        _btnFacturar.Enabled = mesaOcupada;
    }

    // ── Acciones de la Tabla ─────────────────────────────────────────────────

    private async void BuscarProducto(object sender, EventArgs e)
    {
        // Validación: debe haber mesa seleccionada
        if (_mesaSeleccionada == null)
        {
            MessageBox.Show("Seleccione una mesa antes de agregar productos.", "Sin mesa",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string codigo = _txtBuscar.Text.Trim();
        if (string.IsNullOrEmpty(codigo)) return;

        _btnBuscar.Enabled = false;
        try
        {
            var producto = await _apiService.GetProductByCodeAsync(codigo);

            if (producto is null)
            {
                MessageBox.Show($"Producto con código '{codigo}' no encontrado.", "No encontrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si ya existe en la tabla para incrementar cantidad
            foreach (DataGridViewRow row in _tabla.Rows)
            {
                if (row.Cells[COL_PRODUCT_ID].Value?.ToString() == producto.Id.ToString())
                {
                    int cantActual = Convert.ToInt32(row.Cells[COL_CANT].Value);
                    row.Cells[COL_CANT].Value = cantActual + 1;
                    RecalcularFila(row.Index);
                    _txtBuscar.Clear();
                    _txtBuscar.Focus();
                    ActualizarBotones();
                    return;
                }
            }

            // Agregar nueva fila con ProductId oculto
            int rowNum = _tabla.Rows.Count + 1;
            _tabla.Rows.Add(
                producto.Id,         // ProductId (hidden)
                rowNum,              // #
                producto.Name,       // Producto
                producto.Price,      // Precio Unit.
                1,                   // Cant.
                producto.Price       // Total
            );

            ActualizarTotales();
            ActualizarBotones();
            _txtBuscar.Clear();
            _txtBuscar.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error buscando producto: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnBuscar.Enabled = true;
        }
    }

    private void QuitarItem(object sender, EventArgs e)
    {
        if (_tabla.SelectedRows.Count > 0)
        {
            _tabla.Rows.Remove(_tabla.SelectedRows[0]);
        }
        else if (_tabla.Rows.Count > 0)
        {
            _tabla.Rows.RemoveAt(_tabla.Rows.Count - 1);
        }

        // Renumerar
        for (int i = 0; i < _tabla.Rows.Count; i++)
            _tabla.Rows[i].Cells[COL_NUM].Value = i + 1;

        ActualizarTotales();
        ActualizarBotones();
    }

    private void RecalcularFila(int rowIndex)
    {
        var row = _tabla.Rows[rowIndex];
        if (decimal.TryParse(row.Cells[COL_PRECIO].Value?.ToString(), out var precio) &&
            int.TryParse(row.Cells[COL_CANT].Value?.ToString(), out var cant) && cant > 0)
        {
            row.Cells[COL_TOTAL].Value = precio * cant;
        }
        ActualizarTotales();
        ActualizarBotones();
    }

    // ── Botones de Comanda ───────────────────────────────────────────────────

    /// <summary>Pre-Cuenta: consulta el resumen del pedido activo en el servidor.</summary>
    private async void BtnPreCuenta_Click(object sender, EventArgs e)
    {
        if (_mesaSeleccionada == null) return;

        _btnPreCuenta.Enabled = false;
        try
        {
            var preCuenta = await _apiService.GetPreCuentaAsync(_mesaSeleccionada.Id);

            if (preCuenta == null)
            {
                MessageBox.Show("No se encontró un pedido activo para esta mesa.", "Sin pedido",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Guardar orderId para Facturar/SendToKitchen
            _pedidoActivoId = preCuenta.OrderId;

            // Mostrar resumen detallado
            string detalle = string.Join("\n",
                preCuenta.Details.Select(d =>
                    $"  {d.ProductName} x{d.Quantity} = RD$ {d.SubTotal:N2}"));

            string resumen =
                $"=== PRE-CUENTA — Mesa: {preCuenta.TableName} ===\n" +
                $"Mesero: {preCuenta.WaiterName}\n" +
                $"Hora: {preCuenta.Stamp:dd/MM/yyyy HH:mm}\n\n" +
                $"Productos:\n{detalle}\n\n" +
                $"Subtotal : RD$ {preCuenta.SubTotal:N2}\n" +
                $"ITBIS 18%: RD$ {preCuenta.Itbis:N2}\n" +
                $"Propina  : RD$ {preCuenta.Propina:N2}\n" +
                $"─────────────────────\n" +
                $"TOTAL    : RD$ {preCuenta.Total:N2}";

            MessageBox.Show(resumen, "Pre-Cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Ofrecer generación de PDF
            var genPdf = MessageBox.Show(
                "¿Desea generar e imprimir la pre-cuenta en PDF?",
                "Generar PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (genPdf == DialogResult.Yes)
            {
                try
                {
                    string ruta = _pdfService.GenerarTicketVentas(preCuenta, esFactura: false);
                    PdfReportService.AbrirPdf(ruta);
                }
                catch (Exception pdfEx)
                {
                    MessageBox.Show("El PDF se generó pero no se pudo abrir: " + pdfEx.Message,
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al obtener pre-cuenta: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _btnPreCuenta.Enabled = _mesaSeleccionada?.Status.Equals("Occupied",
                StringComparison.OrdinalIgnoreCase) ?? false;
        }
    }

    /// <summary>Enviar a Cocina: crea la orden en el API con los productos de la tabla.</summary>
    private async void BtnCocina_Click(object sender, EventArgs e)
    {
        if (_mesaSeleccionada == null)
        {
            MessageBox.Show("Seleccione una mesa primero.", "Sin mesa",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_tabla.Rows.Count == 0)
        {
            MessageBox.Show("Agregue al menos un producto antes de enviar a cocina.", "Sin productos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Si hay un pedido activo, enviar a cocina directamente
        if (_pedidoActivoId.HasValue)
        {
            _btnCocina.Enabled = false;
            try
            {
                bool ok = await _apiService.SendToKitchenAsync(_pedidoActivoId.Value);
                if (ok)
                    MessageBox.Show("Pedido enviado a cocina exitosamente.", "Enviado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No se pudo enviar a cocina. Verifique el estado del pedido.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ActualizarBotones();
            }
            return;
        }

        // Crear nueva orden con los items de la tabla
        var detalles = new List<CreateOrderDetailDto>();
        foreach (DataGridViewRow row in _tabla.Rows)
        {
            if (!uint.TryParse(row.Cells[COL_PRODUCT_ID].Value?.ToString(), out var prodId)) continue;
            if (!int.TryParse(row.Cells[COL_CANT].Value?.ToString(), out var cant) || cant <= 0) continue;
            if (!decimal.TryParse(row.Cells[COL_PRECIO].Value?.ToString(), out var precio)) continue;

            detalles.Add(new CreateOrderDetailDto
            {
                ProductId = prodId,
                Quantity  = (uint)cant,
                Price     = precio
            });
        }

        if (detalles.Count == 0)
        {
            MessageBox.Show("No hay productos válidos en la comanda.", "Sin productos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var request = new CreateOrderRequestDto
        {
            TableId = _mesaSeleccionada.Id,
            UserId  = _session.CurrentSession?.User.UserId ?? 0,
            Details = detalles
        };

        _btnCocina.Enabled = false;
        try
        {
            var orden = await _apiService.CreateOrderAsync(request);

            if (orden == null)
            {
                MessageBox.Show("No se pudo crear la orden. Verifique los datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _pedidoActivoId = orden.Id;

            // Enviar inmediatamente a cocina
            bool enviado = await _apiService.SendToKitchenAsync(orden.Id);

            // Actualizar visualmente el botón y el estado de la mesa
            ActualizarColorMesa(_btnMesaActiva!, ocupada: true);

            string msg = enviado
                ? $"Orden #{orden.Id} creada y enviada a cocina.\nMesa: {orden.TableName}"
                : $"Orden #{orden.Id} creada. No se pudo enviar a cocina automáticamente.";

            MessageBox.Show(msg, "Enviado a Cocina", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al enviar a cocina: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ActualizarBotones();
        }
    }

    /// <summary>Facturar: cierra el pedido activo y libera la mesa.</summary>
    private async void BtnFacturar_Click(object sender, EventArgs e)
    {
        if (_mesaSeleccionada == null) return;

        // Si no tenemos el orderId local, intentar obtenerlo via pre-cuenta
        if (!_pedidoActivoId.HasValue)
        {
            var pc = await _apiService.GetPreCuentaAsync(_mesaSeleccionada.Id);
            if (pc == null)
            {
                MessageBox.Show("No se encontró un pedido activo para facturar.", "Sin pedido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _pedidoActivoId = pc.OrderId;
        }

        var confirm = MessageBox.Show(
            $"¿Confirmar facturación de la orden #{_pedidoActivoId} para la mesa {_mesaSeleccionada.Name}?",
            "Confirmar Factura", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        _btnFacturar.Enabled = false;
        // Obtener datos completos del pedido para el PDF ANTES de facturar
        var preCuentaParaPdf = await _apiService.GetPreCuentaAsync(_mesaSeleccionada.Id);

        try
        {
            bool ok = await _apiService.FacturarAsync(_pedidoActivoId.Value);

            if (!ok)
            {
                MessageBox.Show("No se pudo facturar. Verifique el estado del pedido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Generar PDF de factura automáticamente
            if (preCuentaParaPdf != null)
            {
                try
                {
                    string rutaPdf = _pdfService.GenerarTicketVentas(preCuentaParaPdf, esFactura: true);
                    PdfReportService.AbrirPdf(rutaPdf);
                }
                catch (Exception pdfEx)
                {
                    MessageBox.Show("Factura registrada, pero el PDF no pudo generarse: " + pdfEx.Message,
                        "Aviso PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show($"Factura generada para mesa {_mesaSeleccionada.Name}.", "Facturado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Liberar la mesa visualmente
            ActualizarColorMesa(_btnMesaActiva!, ocupada: false);

            // Limpiar estado local
            LimpiarComanda();
            _mesaSeleccionada = null;
            _btnMesaActiva    = null;
            _pedidoActivoId   = null;
            _lblMesaInfo.Text = "Seleccione una mesa para comenzar";

            ActualizarBotones();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al facturar: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (_btnFacturar != null)
                _btnFacturar.Enabled = _mesaSeleccionada?.Status.Equals("Occupied",
                    StringComparison.OrdinalIgnoreCase) ?? false;
        }
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private void ActualizarColorMesa(Button btn, bool ocupada)
    {
        btn.BackColor = ocupada ? Color.FromArgb(255, 140, 100) : Color.FromArgb(180, 220, 180);
        btn.ForeColor = Color.Black;
        btn.Text      = ocupada
            ? $"{((TableResponseDto)btn.Tag!).Name}\n●"
            : ((TableResponseDto)btn.Tag!).Name;

        // Actualizar el Tag con el nuevo estado
        var mesaTag = (TableResponseDto)btn.Tag!;
        btn.Tag = new TableResponseDto
        {
            Id     = mesaTag.Id,
            Name   = mesaTag.Name,
            Status = ocupada ? "Occupied" : "Available"
        };
    }

    private void LimpiarComanda()
    {
        _tabla.Rows.Clear();
        _pedidoActivoId = null;
        ActualizarTotales();
    }

    private void ActualizarTotales()
    {
        decimal subtotal = 0;

        foreach (DataGridViewRow row in _tabla.Rows)
        {
            if (row.Cells[COL_TOTAL].Value != null &&
                decimal.TryParse(row.Cells[COL_TOTAL].Value.ToString(), out var rowTotal))
            {
                subtotal += rowTotal;
            }
        }

        decimal itbis   = Math.Round(subtotal * AppConstants.ITBIS_RATE, 2);
        decimal propina = Math.Round(subtotal * AppConstants.PROPINA_RATE, 2);
        decimal total   = subtotal + itbis + propina;

        _lblSubtotal.Text = $"Subtotal : RD$ {subtotal:N2}";
        _lblITBIS.Text    = $"ITBIS 18%: RD$ {itbis:N2}";
        _lblPropina.Text  = $"Propina  : RD$ {propina:N2}";
        _lblTotal.Text    = $"TOTAL    : RD$ {total:N2}";
    }
}
