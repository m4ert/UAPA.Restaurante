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
    private Button       btnSave = null!, btnUpdateStock = null!;

    // Almacena los productos actualmente visibles para el PDF
    private List<ProductResponseDto> _productosVisibles = [];
    private string? _categoriaFiltro;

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
        this.Size          = new Size(950, 590);
        this.StartPosition = FormStartPosition.CenterParent;

        Panel pnlInput = new Panel
        {
            Dock    = DockStyle.Left,
            Width   = 280,
            Padding = new Padding(10)
        };

        Label lblCode  = new Label() { Text = "Código:",           Dock = DockStyle.Top, Height = 20 };
        txtCode        = new TextBox() { Dock = DockStyle.Top };

        Label lblName  = new Label() { Text = "Nombre Producto:",  Dock = DockStyle.Top, Height = 20 };
        txtName        = new TextBox() { Dock = DockStyle.Top };

        Label lblStock = new Label() { Text = "Stock Inicial:",    Dock = DockStyle.Top, Height = 20 };
        txtStock       = new TextBox() { Dock = DockStyle.Top };

        Label lblPrice = new Label() { Text = "Precio:",           Dock = DockStyle.Top, Height = 20 };
        txtPrice       = new TextBox() { Dock = DockStyle.Top };

        Label lblCat   = new Label() { Text = "Categoría:",        Dock = DockStyle.Top, Height = 20 };
        cmbCategory    = new ComboBox
        {
            Dock            = DockStyle.Top,
            DropDownStyle   = ComboBoxStyle.DropDownList,
            DisplayMember   = "Name",
            ValueMember     = "Id"
        };
        cmbCategory.SelectedIndexChanged += FiltrarPorCategoria;

        btnSave = new Button
        {
            Text   = "Registrar Nuevo Producto",
            Dock   = DockStyle.Top,
            Height = 40,
            Margin = new Padding(0, 15, 0, 0)
        };
        btnSave.Click += BtnSave_Click;

        btnUpdateStock = new Button
        {
            Text   = "Actualizar Stock Seleccionado",
            Dock   = DockStyle.Bottom,
            Height = 40
        };
        btnUpdateStock.Click += BtnUpdateStock_Click;

        // ── Botón Exportar PDF ─────────────────────────────────────────────
        Button btnExportarPdf = new Button
        {
            Text      = "Exportar Existencias PDF",
            Dock      = DockStyle.Bottom,
            Height    = 40,
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnExportarPdf.FlatAppearance.BorderSize = 0;
        btnExportarPdf.Click += BtnExportarPdf_Click;

        pnlInput.Controls.AddRange(new Control[]
        {
            btnSave, cmbCategory, lblCat, txtPrice, lblPrice,
            txtStock, lblStock, txtName, lblName, txtCode, lblCode,
            btnUpdateStock, btnExportarPdf
        });

        dgvProducts = new DataGridView
        {
            Dock                = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly            = true,
            AllowUserToAddRows  = false
        };
        dgvProducts.CellFormatting += DgvProducts_CellFormatting;

        this.Controls.Add(dgvProducts);
        this.Controls.Add(pnlInput);
    }

    private async void CargarDatos()
    {
        var categories = await _apiService.GetCategoriesAsync();

        // Agregar opción "Todas" al inicio
        var catList = new List<CategoryResponseDto>
        {
            new CategoryResponseDto(0, "TODOS", "— Todas las categorías —")
        };
        catList.AddRange(categories);

        cmbCategory.SelectedIndexChanged -= FiltrarPorCategoria; // evitar disparo temprano
        cmbCategory.DataSource = catList;
        cmbCategory.SelectedIndexChanged += FiltrarPorCategoria;

        var products = await _apiService.GetProductsAsync();
        _productosVisibles = products;
        _categoriaFiltro   = null;
        dgvProducts.DataSource = new List<ProductResponseDto>(products);
    }

    private void FiltrarPorCategoria(object? sender, EventArgs e)
    {
        if (cmbCategory.SelectedItem is not CategoryResponseDto cat) return;
        if (cat.Id == 0)
        {
            // Mostrar todos
            dgvProducts.DataSource = new List<ProductResponseDto>(_productosVisibles);
            _categoriaFiltro = null;
        }
        else
        {
            var filtrados = _productosVisibles
                .Where(p => p.CategoryId == cat.Id)
                .ToList();
            dgvProducts.DataSource = filtrados;
            _categoriaFiltro = cat.Name;
        }
    }

    private async void BtnSave_Click(object sender, EventArgs e)
    {
        if (cmbCategory.SelectedItem is not CategoryResponseDto selCat || selCat.Id == 0)
        {
            MessageBox.Show("Seleccione una categoría válida (no 'Todas').", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        uint catId = selCat.Id;

        if (!int.TryParse(txtStock.Text, out int stock) ||
            !decimal.TryParse(txtPrice.Text, out decimal price))
        {
            MessageBox.Show("Verifique que Stock y Precio sean valores numéricos.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var request = new CreateProductRequestDto(
            txtCode.Text.Trim(),
            txtName.Text.Trim(),
            stock,
            price,
            catId
        );

        var success = await _apiService.CreateProductAsync(request);
        if (success)
        {
            MessageBox.Show("Producto registrado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            await RecargarProductosAsync();
        }
        else
        {
            MessageBox.Show("No se pudo registrar el producto. Verifique los datos.", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnUpdateStock_Click(object sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is ProductResponseDto product)
        {
            if (!int.TryParse(txtStock.Text, out int newStock))
            {
                MessageBox.Show("Ingrese un valor numérico para el stock.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var request = new UpdateProductRequestDto(
                product.Code,
                product.Name,
                newStock,
                product.Price,
                product.CategoryId
            );

            var success = await _apiService.UpdateProductAsync(product.Id, request);
            if (success)
            {
                MessageBox.Show("Stock actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await RecargarProductosAsync();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el stock.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private async void BtnExportarPdf_Click(object sender, EventArgs e)
    {
        // Tomar los productos actualmente visibles en el DataGridView (respetando filtro)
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

    private async Task RecargarProductosAsync()
    {
        var products = await _apiService.GetProductsAsync();
        _productosVisibles = products;
        FiltrarPorCategoria(null, EventArgs.Empty); // reaplicar filtro actual
    }

    private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvProducts.Columns[e.ColumnIndex].Name == "Stock" && e.Value != null)
        {
            if (int.TryParse(e.Value.ToString(), out int stock) &&
                stock <= AppConstants.LOW_STOCK_THRESHOLD)
            {
                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.SelectionForeColor = Color.Red;
            }
        }
    }
}
