using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Categories;
using Restaurant.Shared.DTOs.Products;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Products;

public class InventarioForm : Form
{
    private readonly IApiService _apiService;
    private DataGridView dgvProducts;
    private TextBox txtName, txtCode, txtStock, txtPrice;
    private ComboBox cmbCategory;
    private Button btnSave, btnUpdateStock;

    public InventarioForm(IApiService apiService)
    {
        _apiService = apiService;
        InitializeComponent();
        CargarDatos();
    }

    private void InitializeComponent()
    {
        this.Text = "Gestión de Inventario";
        this.Size = new Size(950, 550);
        this.StartPosition = FormStartPosition.CenterParent;

        Panel pnlInput = new Panel() { Dock = DockStyle.Left, Width = 280, Padding = new Padding(10) };

        Label lblCode = new Label() { Text = "Código:", Dock = DockStyle.Top, Height = 20 };
        txtCode = new TextBox() { Dock = DockStyle.Top };

        Label lblName = new Label() { Text = "Nombre Producto:", Dock = DockStyle.Top, Height = 20 };
        txtName = new TextBox() { Dock = DockStyle.Top };

        Label lblStock = new Label() { Text = "Stock Inicial:", Dock = DockStyle.Top, Height = 20 };
        txtStock = new TextBox() { Dock = DockStyle.Top };

        Label lblPrice = new Label() { Text = "Precio:", Dock = DockStyle.Top, Height = 20 };
        txtPrice = new TextBox() { Dock = DockStyle.Top };

        Label lblCat = new Label() { Text = "Categoría:", Dock = DockStyle.Top, Height = 20 };
        cmbCategory = new ComboBox() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbCategory.DisplayMember = "Name";
        cmbCategory.ValueMember = "Id";

        btnSave = new Button() { Text = "Registrar Nuevo Producto", Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 15, 0, 0) };
        btnSave.Click += BtnSave_Click;

        btnUpdateStock = new Button() { Text = "Actualizar Stock Seleccionado", Dock = DockStyle.Bottom, Height = 40 };
        btnUpdateStock.Click += BtnUpdateStock_Click;

        pnlInput.Controls.AddRange(new Control[] { btnSave, cmbCategory, lblCat, txtPrice, lblPrice, txtStock, lblStock, txtName, lblName, txtCode, lblCode, btnUpdateStock });

        dgvProducts = new DataGridView()
        {
            Dock = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly = true,
            AllowUserToAddRows = false
        };
        dgvProducts.CellFormatting += DgvProducts_CellFormatting;

        this.Controls.Add(dgvProducts);
        this.Controls.Add(pnlInput);
    }

    private async void CargarDatos()
    {
        var categories = await _apiService.GetCategoriesAsync();
        cmbCategory.DataSource = categories;

        var products = await _apiService.GetProductsAsync();
        dgvProducts.DataSource = products;
    }

    private async void BtnSave_Click(object sender, EventArgs e)
    {
        if (cmbCategory.SelectedValue == null) return;

        var request = new CreateProductRequestDto(
            txtCode.Text,
            txtName.Text,
            int.Parse(txtStock.Text),
            decimal.Parse(txtPrice.Text),
            (uint)cmbCategory.SelectedValue
        );

        var success = await _apiService.CreateProductAsync(request);
        if (success)
        {
            MessageBox.Show("Producto registrado.");
            CargarDatos();
        }
    }

    private async void BtnUpdateStock_Click(object sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is ProductResponseDto product)
        {
            if (int.TryParse(txtStock.Text, out int newStock))
            {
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
                    MessageBox.Show("Stock actualizado.");
                    CargarDatos();
                }
            }
        }
    }

    private void DgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvProducts.Columns[e.ColumnIndex].Name == "Stock" && e.Value != null)
        {
            if (int.TryParse(e.Value.ToString(), out int stock) && stock <= 5)
            {
                e.CellStyle.ForeColor = Color.Red;
                e.CellStyle.SelectionForeColor = Color.Red;
            }
        }
    }
}
