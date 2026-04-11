using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Products;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Products;

public class InventarioForm : Form
{
    private readonly IApiService      _apiService;
    private readonly PdfReportService _pdfService;

    private DataGridView dgvProducts = null!;
    private TextBox      txtName = null!, txtCode = null!, txtStock = null!, txtPrice = null!;
    private ComboBox     cmbCategory = null!;
    private Button       btnSave = null!;
    private Button       btnDelete = null!;

    // ── State ─────────────────────────────────────────────────────────────────
    private List<ProductResponseDto> _productosVisibles = [];
    private string? _categoriaFiltro;
    /// <summary>
    /// When not null, the form is in Update mode; null means Create mode.
    /// </summary>
    private uint? _selectedProductId = null;

    public InventarioForm(IApiService apiService, PdfReportService pdfService)
    {
        _apiService = apiService;
        _pdfService = pdfService;
        InitializeComponent();
        CargarDatos();
    }

    private void InitializeComponent()
    {
        this.Text          = "Gestión de Inventario";
        this.Size          = new Size(980, 610);
        this.StartPosition = FormStartPosition.CenterParent;

        // ── Left panel ────────────────────────────────────────────────────────
        Panel pnlInput = new Panel
        {
            Dock    = DockStyle.Left,
            Width   = 290,
            Padding = new Padding(12)
        };

        // Mode label (Create / Edit)
        Label lblMode = new Label
        {
            Name     = "lblMode",
            Text     = "Nuevo Producto",
            Font     = new Font("Segoe UI", 10, FontStyle.Bold),
            Dock     = DockStyle.Top,
            Height   = 28,
            ForeColor = Color.FromArgb(0, 102, 204)
        };

        Label lblCode  = new Label { Text = "Código:",           Dock = DockStyle.Top, Height = 20 };
        txtCode        = new TextBox { Dock = DockStyle.Top };

        Label lblName  = new Label { Text = "Nombre Producto:",  Dock = DockStyle.Top, Height = 20 };
        txtName        = new TextBox { Dock = DockStyle.Top };

        Label lblStock = new Label { Text = "Stock:",            Dock = DockStyle.Top, Height = 20 };
        txtStock       = new TextBox { Dock = DockStyle.Top };

        Label lblPrice = new Label { Text = "Precio:",           Dock = DockStyle.Top, Height = 20 };
        txtPrice       = new TextBox { Dock = DockStyle.Top };

        Label lblCat   = new Label { Text = "Categoría:",        Dock = DockStyle.Top, Height = 20 };
        cmbCategory    = new ComboBox
        {
            Dock          = DockStyle.Top,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "Name",
            ValueMember   = "Id"
        };
        cmbCategory.SelectedIndexChanged += FiltrarPorCategoria;

        btnSave = new Button
        {
            Text      = "Salvar",
            Dock      = DockStyle.Top,
            Height    = 42,
            Margin    = new Padding(0, 16, 0, 0),
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += BtnSave_Click;

        btnDelete = new Button
        {
            Text      = "Eliminar Seleccionado",
            Dock      = DockStyle.Top,
            Height    = 38,
            Margin    = new Padding(0, 6, 0, 0),
            BackColor = Color.FromArgb(200, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled   = false
        };
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Click += BtnDelete_Click;

        Button btnNuevo = new Button
        {
            Text      = "Nuevo",
            Dock      = DockStyle.Top,
            Height    = 36,
            Margin    = new Padding(0, 4, 0, 0),
            FlatStyle = FlatStyle.Flat
        };
        btnNuevo.Click += (_, _) => LimpiarFormulario();

        // ── Botón Exportar PDF ────────────────────────────────────────────────
        Button btnExportarPdf = new Button
        {
            Text      = "Exportar PDF",
            Dock      = DockStyle.Bottom,
            Height    = 40,
            BackColor = Color.FromArgb(40, 160, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnExportarPdf.FlatAppearance.BorderSize = 0;
        btnExportarPdf.Click += BtnExportarPdf_Click;

        pnlInput.Controls.AddRange(new Control[]
        {
            // Added bottom-to-top (DockStyle.Top reverses visual order)
            btnSave, btnDelete, btnNuevo,
            cmbCategory, lblCat,
            txtPrice, lblPrice,
            txtStock, lblStock,
            txtName, lblName,
            txtCode, lblCode,
            lblMode,
            btnExportarPdf
        });

        // ── Grid ──────────────────────────────────────────────────────────────
        dgvProducts = new DataGridView
        {
            Dock                = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly            = true,
            AllowUserToAddRows  = false,
            MultiSelect         = false
        };
        dgvProducts.CellFormatting    += DgvProducts_CellFormatting;
        dgvProducts.SelectionChanged  += DgvProducts_SelectionChanged;

        this.Controls.Add(dgvProducts);
        this.Controls.Add(pnlInput);
    }

    // ── Data loading ──────────────────────────────────────────────────────────

    private async void CargarDatos()
    {
        var categories = await _apiService.GetCategoriesAsync();

        var catList = new List<CategoryResponseDto>
        {
            new CategoryResponseDto(0, "TODOS", "— Todas las categorías —")
        };
        catList.AddRange(categories);

        cmbCategory.SelectedIndexChanged -= FiltrarPorCategoria;
        cmbCategory.DataSource = catList;
        cmbCategory.SelectedIndexChanged += FiltrarPorCategoria;

        var products = await _apiService.GetProductsAsync();
        _productosVisibles = products;
        _categoriaFiltro   = null;
        dgvProducts.DataSource = new List<ProductResponseDto>(products);
    }

    private async Task RecargarProductosAsync()
    {
        var products = await _apiService.GetProductsAsync();
        _productosVisibles = products;
        FiltrarPorCategoria(null, EventArgs.Empty);
    }

    // ── Reactive selection: load fields from selected row ─────────────────────

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is ProductResponseDto product)
        {
            _selectedProductId = product.Id;

            txtCode.Text  = product.Code;
            txtName.Text  = product.Name;
            txtStock.Text = product.Stock.ToString();
            txtPrice.Text = product.Price.ToString("F2");

            // Select matching category in the ComboBox (skip the "TODOS" entry)
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (cmbCategory.Items[i] is CategoryResponseDto cat && cat.Id == product.CategoryId)
                {
                    cmbCategory.SelectedIndexChanged -= FiltrarPorCategoria;
                    cmbCategory.SelectedIndex = i;
                    cmbCategory.SelectedIndexChanged += FiltrarPorCategoria;
                    break;
                }
            }

            ActualizarModoUI(editMode: true);
            btnDelete.Enabled = true;
        }
    }

    private void LimpiarFormulario()
    {
        _selectedProductId = null;
        txtCode.Text  = string.Empty;
        txtName.Text  = string.Empty;
        txtStock.Text = string.Empty;
        txtPrice.Text = string.Empty;
        dgvProducts.ClearSelection();
        btnDelete.Enabled = false;
        ActualizarModoUI(editMode: false);
    }

    private void ActualizarModoUI(bool editMode)
    {
        var lblMode = this.Controls.Find("lblMode", true).FirstOrDefault() as Label;
        if (lblMode == null) return;

        if (editMode)
        {
            lblMode.Text      = "Editando Producto";
            lblMode.ForeColor = Color.FromArgb(180, 90, 0);
            btnSave.Text      = "Salvar";
        }
        else
        {
            lblMode.Text      = "Nuevo Producto";
            lblMode.ForeColor = Color.FromArgb(0, 102, 204);
            btnSave.Text      = "Registrar";
        }
    }

    // ── Category filter ───────────────────────────────────────────────────────

    private void FiltrarPorCategoria(object? sender, EventArgs e)
    {
        if (cmbCategory.SelectedItem is not CategoryResponseDto cat) return;
        if (cat.Id == 0)
        {
            dgvProducts.DataSource = new List<ProductResponseDto>(_productosVisibles);
            _categoriaFiltro = null;
        }
        else
        {
            var filtrados = _productosVisibles.Where(p => p.CategoryId == cat.Id).ToList();
            dgvProducts.DataSource = filtrados;
            _categoriaFiltro = cat.Name;
        }

        // Clear selection when filter changes
        _selectedProductId = null;
        btnDelete.Enabled  = false;
        ActualizarModoUI(editMode: false);
    }

    // ── Save (Create or Update) ───────────────────────────────────────────────

    private async void BtnSave_Click(object sender, EventArgs e)
    {
        if (cmbCategory.SelectedItem is not CategoryResponseDto selCat || selCat.Id == 0)
        {
            MessageBox.Show("Seleccione una categoría válida (no 'Todas').", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtStock.Text, out int stock) ||
            !decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("Verifique que Stock y Precio sean valores numéricos.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_selectedProductId.HasValue)
        {
            // ── UPDATE ──────────────────────────────────────────────────
            var request = new UpdateProductRequestDto(
                txtCode.Text.Trim(),
                txtName.Text.Trim(),
                stock,
                price,
                selCat.Id
            );

            var ok = await _apiService.UpdateProductAsync(_selectedProductId.Value, request);
            if (ok)
            {
                MessageBox.Show("Producto actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                await RecargarProductosAsync();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el producto.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            // ── CREATE ──────────────────────────────────────────────────
            var request = new CreateProductRequestDto(
                txtCode.Text.Trim(),
                txtName.Text.Trim(),
                stock,
                price,
                selCat.Id
            );

            var ok = await _apiService.CreateProductAsync(request);
            if (ok)
            {
                MessageBox.Show("Producto registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                await RecargarProductosAsync();
            }
            else
            {
                MessageBox.Show("No se pudo registrar el producto. Verifique los datos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private async void BtnDelete_Click(object sender, EventArgs e)
    {
        if (!_selectedProductId.HasValue) return;

        var confirm = MessageBox.Show(
            $"¿Eliminar el producto '{txtName.Text}'?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        // IApiService doesn't have DeleteProductAsync yet; 
        // we'll call the product endpoint directly via the existing UpdateProductAsync pattern.
        // For now we show not-implemented until the interface is extended.
        MessageBox.Show("Eliminación no implementada en esta versión del cliente. Use el Panel Admin.", 
            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private async void BtnExportarPdf_Click(object sender, EventArgs e)
    {
        var productosParaPdf = (dgvProducts.DataSource as List<ProductResponseDto>) ?? _productosVisibles;

        if (productosParaPdf.Count == 0)
        {
            MessageBox.Show("No hay productos para exportar.", "Sin datos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string ruta = _pdfService.GenerarReporteInventario(productosParaPdf, _categoriaFiltro);
            PdfReportService.AbrirPdf(ruta);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al generar el PDF: " + ex.Message, "Error PDF",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Formatting ────────────────────────────────────────────────────────────

    private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvProducts.Columns[e.ColumnIndex].Name == "Stock" && e.Value != null)
        {
            if (int.TryParse(e.Value.ToString(), out int stock) &&
                stock <= AppConstants.LOW_STOCK_THRESHOLD)
            {
                e.CellStyle.ForeColor          = Color.Red;
                e.CellStyle.SelectionForeColor = Color.Red;
            }
        }
    }
}
