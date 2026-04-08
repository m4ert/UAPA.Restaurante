using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant.Client.Services;
using Restaurant.Shared.Enums;

namespace Restaurant.Client.Features.Admin;

public class ReportesForm : Form
{
    private readonly IApiService      _apiService;
    private readonly SessionContext   _session;
    private readonly PdfReportService _pdfService;

    private DataGridView    tabla       = null!;
    private DateTimePicker  dtInicio    = null!;
    private DateTimePicker  dtFin       = null!;
    private Label           lblTotal    = null!;
    private Button          btnBuscar   = null!;
    private Button          btnPDF      = null!;
    private Button          btnImprimir = null!;

    public ReportesForm(IApiService apiService, SessionContext session, PdfReportService pdfService)
    {
        _apiService = apiService;
        _session    = session;
        _pdfService = pdfService;

        // Validación de rol: solo Administrator puede ver reportes financieros
        if (!_session.HasRole(UserRole.Administrator))
        {
            this.Load += (s, e) =>
            {
                MessageBox.Show(
                    "Acceso denegado.\nSolo los administradores pueden ver los reportes financieros.",
                    "Sin permisos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
            };
            return;
        }

        this.Text      = "Reportes Financieros";
        this.Size      = new Size(1100, 690);
        this.BackColor = Color.FromArgb(245, 245, 245);

        CrearUI();
    }

    // ── Construcción de UI ───────────────────────────────────────────────────

    private void CrearUI()
    {
        Label titulo = new Label()
        {
            Text     = "Reportes Financieros",
            Font     = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(20, 20),
            AutoSize = true
        };
        this.Controls.Add(titulo);

        // ── Botones superiores ───────────────────────────────────────────────
        btnImprimir = new Button()
        {
            Text     = "Imprimir / PDF",
            Location = new Point(760, 20),
            Size     = new Size(130, 30)
        };
        btnImprimir.Click += BtnGenerarPdf_Click;
        this.Controls.Add(btnImprimir);

        Button btnAyuda = new Button()
        {
            Text     = "? Ayuda",
            Location = new Point(900, 20),
            Size     = new Size(80, 30)
        };
        btnAyuda.Click += (s, e) => MessageBox.Show(
            "Seleccione el rango de fechas y haga clic en 'Buscar'.\n" +
            "Luego use 'Generar Reporte PDF' para exportar el resultado.",
            "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Controls.Add(btnAyuda);

        // ── Filtros ──────────────────────────────────────────────────────────
        GroupBox filtros = new GroupBox()
        {
            Text     = "Filtros de Reporte",
            Location = new Point(20, 60),
            Size     = new Size(1040, 80)
        };
        this.Controls.Add(filtros);

        Label lblInicio = new Label() { Text = "Fecha Inicio:", Location = new Point(20, 30) };
        filtros.Controls.Add(lblInicio);

        dtInicio = new DateTimePicker()
        {
            Location     = new Point(110, 25),
            Format        = DateTimePickerFormat.Custom,
            CustomFormat  = "dd/MM/yyyy",
            Value         = DateTime.Today.AddDays(-30)
        };
        filtros.Controls.Add(dtInicio);

        Label lblFin = new Label() { Text = "Fecha Fin:", Location = new Point(350, 30) };
        filtros.Controls.Add(lblFin);

        dtFin = new DateTimePicker()
        {
            Location     = new Point(430, 25),
            Format        = DateTimePickerFormat.Custom,
            CustomFormat  = "dd/MM/yyyy",
            Value         = DateTime.Today
        };
        filtros.Controls.Add(dtFin);

        btnBuscar = new Button()
        {
            Text     = "Buscar",
            Location = new Point(700, 23),
            Size     = new Size(80, 30)
        };
        btnBuscar.Click += BtnBuscar_Click;
        filtros.Controls.Add(btnBuscar);

        // ── Tabla ────────────────────────────────────────────────────────────
        tabla = new DataGridView()
        {
            Location                         = new Point(20, 150),
            Size                             = new Size(1040, 360),
            AutoSizeColumnsMode              = DataGridViewAutoSizeColumnsMode.Fill,
            AutoSizeRowsMode                 = DataGridViewAutoSizeRowsMode.AllCells,
            DefaultCellStyle                 = { WrapMode = DataGridViewTriState.True },
            RowTemplate                      = { Height = 30 },
            ReadOnly                         = true,
            AllowUserToAddRows               = false,
            EnableHeadersVisualStyles        = false,
            ColumnHeadersDefaultCellStyle    =
            {
                BackColor = Color.FromArgb(0, 102, 204),
                ForeColor = Color.White
            }
        };

        tabla.Columns.Add("Fecha",    "Fecha");
        tabla.Columns.Add("Ingresos", "Ingresos Brutos");
        tabla.Columns.Add("ITBIS",    $"ITBIS ({AppConstants.ITBIS_RATE:P0})");
        tabla.Columns.Add("Propina",  $"Propina ({AppConstants.PROPINA_RATE:P0})");
        tabla.Columns.Add("Total",    "Total Neto");

        this.Controls.Add(tabla);

        // ── Total General ────────────────────────────────────────────────────
        lblTotal = new Label()
        {
            Text      = "TOTAL: —",
            ForeColor = Color.FromArgb(0, 102, 204),
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            Location  = new Point(600, 525),
            AutoSize  = true
        };
        this.Controls.Add(lblTotal);

        // ── Botón Generar PDF ────────────────────────────────────────────────
        btnPDF = new Button()
        {
            Text      = "Generar Reporte PDF",
            Location  = new Point(760, 575),
            Size      = new Size(200, 45),
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled   = false   // se habilita cuando hay datos cargados
        };
        btnPDF.FlatAppearance.BorderSize = 0;
        btnPDF.Click += BtnGenerarPdf_Click;
        this.Controls.Add(btnPDF);

        // Cargar automáticamente el rango por defecto
        CargarReporte();
    }

    // ── Carga del Reporte ────────────────────────────────────────────────────

    private async void BtnBuscar_Click(object sender, EventArgs e)
    {
        if (dtInicio.Value > dtFin.Value)
        {
            MessageBox.Show("La fecha de inicio no puede ser posterior a la fecha fin.",
                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        await CargarReporte();
    }

    private async Task CargarReporte()
    {
        btnBuscar.Enabled = false;
        btnPDF.Enabled    = false;
        tabla.Rows.Clear();
        lblTotal.Text = "TOTAL: Cargando...";

        try
        {
            var reporte = await _apiService.GetFinancialReportAsync(dtInicio.Value, dtFin.Value);

            decimal totalNeto = 0;

            foreach (var item in reporte.Items)
            {
                tabla.Rows.Add(
                    item.Fecha.ToString("dd/MM/yyyy"),
                    $"RD$ {item.IngresosBrutos:N2}",
                    $"RD$ {item.ITBIS:N2}",
                    $"RD$ {item.Propina:N2}",
                    $"RD$ {item.NetTotal:N2}"
                );
                totalNeto += item.NetTotal;
            }

            lblTotal.Text = reporte.Items.Count > 0
                ? $"TOTAL NETO: RD$ {totalNeto:N2}"
                : "TOTAL: RD$ 0.00 — Sin datos en el período";

            // Habilitar PDF solo si hay datos
            btnPDF.Enabled = reporte.Items.Count > 0;

            // Guardar el reporte en memoria para el handler del botón
            _ultimoReporte   = reporte;
            _ultimoDesde     = dtInicio.Value;
            _ultimoHasta     = dtFin.Value;
        }
        catch (Exception ex)
        {
            lblTotal.Text = "TOTAL: Error";
            MessageBox.Show("Error al obtener el reporte: " + ex.Message,
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnBuscar.Enabled = true;
        }
    }

    // Estado para el PDF (el último reporte cargado)
    private Restaurant.Shared.DTOs.Reports.FinancialReportResponse? _ultimoReporte;
    private DateTime _ultimoDesde;
    private DateTime _ultimoHasta;

    // ── Generación de PDF ────────────────────────────────────────────────────

    private void BtnGenerarPdf_Click(object sender, EventArgs e)
    {
        if (_ultimoReporte == null || _ultimoReporte.Items.Count == 0)
        {
            MessageBox.Show(
                "No hay datos cargados. Haga clic en 'Buscar' primero para cargar el reporte.",
                "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string generadoPor = _session.UserFullName;
            string ruta = _pdfService.GenerarReporteFinanciero(
                _ultimoReporte, _ultimoDesde, _ultimoHasta, generadoPor);

            PdfReportService.AbrirPdf(ruta);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al generar el reporte PDF: " + ex.Message,
                "Error PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
