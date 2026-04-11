using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Categories;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Admin;

/// <summary>
/// Ventana de configuración del sistema.
/// Tab 1 — Mesas: Ajusta la cantidad de mesas del local.
/// Tab 2 — Categorías: CRUD completo de categorías de inventario.
/// Solo accesible para rol Administrator.
/// </summary>
public class ConfiguracionForm : Form
{
    private readonly IApiService    _apiService;
    private readonly SessionContext _session;

    // ── Category tab state ────────────────────────────────────────────────────
    private DataGridView _dgvCat     = null!;
    private TextBox      _txtCatCode = null!, _txtCatName = null!;
    private Button       _btnCatSave = null!, _btnCatDelete = null!;
    private uint?        _selectedCatId = null;
    private List<CategoryResponseDto> _categories = [];

    public ConfiguracionForm(IApiService apiService, SessionContext session)
    {
        _apiService = apiService;
        _session    = session;
        InitializeComponent();
        _ = CargarCategorias();
    }

    private void InitializeComponent()
    {
        this.Text          = "Configuración del Sistema";
        this.Size          = new Size(780, 520);
        this.StartPosition = FormStartPosition.CenterParent;
        this.MinimizeBox   = false;

        var tabs = new TabControl { Dock = DockStyle.Fill };

        tabs.TabPages.Add(CrearTabMesas());
        tabs.TabPages.Add(CrearTabCategorias());

        this.Controls.Add(tabs);
    }

    // ─── Tab: Mesas ───────────────────────────────────────────────────────────

    private TabPage CrearTabMesas()
    {
        var tab = new TabPage("Mesas");

        var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var title = new Label
        {
            Text      = "Cantidad de Mesas del Local",
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            AutoSize  = true,
            Location  = new Point(20, 20)
        };

        var desc = new Label
        {
            Text     = "Establezca el número total de mesas. Si reduce la cantidad, sólo se\n" +
                       "eliminan las mesas que actualmente no tienen órdenes activas.",
            AutoSize = true,
            Location = new Point(20, 55),
            ForeColor = Color.DimGray
        };

        var lblCount = new Label
        {
            Text     = "Número de mesas:",
            AutoSize = true,
            Location = new Point(20, 115)
        };

        var numMesas = new NumericUpDown
        {
            Minimum  = 1,
            Maximum  = 100,
            Value    = 10,
            Location = new Point(145, 112),
            Width    = 80
        };

        var lblResult = new Label
        {
            AutoSize  = true,
            Location  = new Point(20, 180),
            ForeColor = Color.DimGray,
            Text      = ""
        };

        var btnAplicar = new Button
        {
            Text      = "Aplicar",
            Location  = new Point(20, 145),
            Size      = new Size(120, 35),
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAplicar.FlatAppearance.BorderSize = 0;
        btnAplicar.Click += async (_, _) =>
        {
            btnAplicar.Enabled = false;
            lblResult.Text = "Aplicando cambios...";

            var ok = await _apiService.ResetTableCountAsync((int)numMesas.Value);
            lblResult.Text     = ok
                ? $"Configuración aplicada. Mesas: {numMesas.Value}"
                : "No se pudo aplicar el cambio. ¿Hay mesas ocupadas?";
            lblResult.ForeColor = ok ? Color.Green : Color.Red;
            btnAplicar.Enabled  = true;
        };

        pnl.Controls.AddRange(new Control[] { title, desc, lblCount, numMesas, btnAplicar, lblResult });
        tab.Controls.Add(pnl);
        return tab;
    }

    // ─── Tab: Categorías ──────────────────────────────────────────────────────

    private TabPage CrearTabCategorias()
    {
        var tab = new TabPage("Categorías de Inventario");

        // Left: form
        var pnlForm = new Panel
        {
            Dock    = DockStyle.Left,
            Width   = 250,
            Padding = new Padding(12)
        };

        var lblModo = new Label
        {
            Name      = "lblCatMode",
            Text      = "Nueva Categoría",
            Font      = new Font("Segoe UI", 10, FontStyle.Bold),
            Dock      = DockStyle.Top,
            Height    = 28,
            ForeColor = Color.FromArgb(0, 102, 204)
        };

        var lblCode = new Label { Text = "Código:",  Dock = DockStyle.Top, Height = 20 };
        _txtCatCode = new TextBox { Dock = DockStyle.Top };

        var lblName = new Label { Text = "Nombre:", Dock = DockStyle.Top, Height = 20 };
        _txtCatName = new TextBox { Dock = DockStyle.Top };

        _btnCatSave = new Button
        {
            Text      = "Guardar",
            Dock      = DockStyle.Top,
            Height    = 40,
            Margin    = new Padding(0, 14, 0, 0),
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        _btnCatSave.FlatAppearance.BorderSize = 0;
        _btnCatSave.Click += BtnCatSave_Click;

        _btnCatDelete = new Button
        {
            Text      = "Eliminar",
            Dock      = DockStyle.Top,
            Height    = 36,
            Margin    = new Padding(0, 6, 0, 0),
            BackColor = Color.FromArgb(200, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Enabled   = false
        };
        _btnCatDelete.FlatAppearance.BorderSize = 0;
        _btnCatDelete.Click += BtnCatDelete_Click;

        var btnNuevaCat = new Button
        {
            Text      = "Nueva",
            Dock      = DockStyle.Top,
            Height    = 34,
            Margin    = new Padding(0, 4, 0, 0),
            FlatStyle = FlatStyle.Flat
        };
        btnNuevaCat.Click += (_, _) => LimpiarFormCat();

        pnlForm.Controls.AddRange(new Control[]
        {
            _btnCatSave, _btnCatDelete, btnNuevaCat,
            _txtCatName, lblName,
            _txtCatCode, lblCode,
            lblModo
        });

        // Right: grid
        _dgvCat = new DataGridView
        {
            Dock                = DockStyle.Fill,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly            = true,
            AllowUserToAddRows  = false,
            MultiSelect         = false
        };
        _dgvCat.SelectionChanged += DgvCat_SelectionChanged;

        tab.Controls.Add(_dgvCat);
        tab.Controls.Add(pnlForm);
        return tab;
    }

    // ─── Category CRUD handlers ───────────────────────────────────────────────

    private async Task CargarCategorias()
    {
        _categories = await _apiService.GetCategoriesAsync();
        _dgvCat.DataSource = new List<CategoryResponseDto>(_categories);
    }

    private void DgvCat_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvCat.CurrentRow?.DataBoundItem is CategoryResponseDto cat)
        {
            _selectedCatId   = cat.Id;
            _txtCatCode.Text = cat.Code;
            _txtCatName.Text = cat.Name;

            var lblModo = this.Controls.Find("lblCatMode", true).FirstOrDefault() as Label;
            if (lblModo != null)
            {
                lblModo.Text      = "Editando Categoría";
                lblModo.ForeColor = Color.FromArgb(180, 90, 0);
            }
            _btnCatSave.Text    = "Actualizar";
            _btnCatDelete.Enabled = true;
        }
    }

    private void LimpiarFormCat()
    {
        _selectedCatId     = null;
        _txtCatCode.Text   = string.Empty;
        _txtCatName.Text   = string.Empty;
        _btnCatDelete.Enabled = false;
        _btnCatSave.Text   = "Guardar";
        _dgvCat.ClearSelection();

        var lblModo = this.Controls.Find("lblCatMode", true).FirstOrDefault() as Label;
        if (lblModo != null)
        {
            lblModo.Text      = "Nueva Categoría";
            lblModo.ForeColor = Color.FromArgb(0, 102, 204);
        }
    }

    private async void BtnCatSave_Click(object sender, EventArgs e)
    {
        string code = _txtCatCode.Text.Trim().ToUpper();
        string name = _txtCatName.Text.Trim();

        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Código y Nombre son obligatorios.", "Validación",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var requestDto = new CategoryRequestDto(code, name);

        if (_selectedCatId.HasValue)
        {
            var updated = await _apiService.UpdateCategoryAsync(_selectedCatId.Value, requestDto);
            if (updated != null)
            {
                MessageBox.Show("Categoría actualizada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormCat();
                await CargarCategorias();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar la categoría.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            var created = await _apiService.CreateCategoryAsync(requestDto);
            if (created != null)
            {
                MessageBox.Show("Categoría creada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormCat();
                await CargarCategorias();
            }
            else
            {
                MessageBox.Show("No se pudo crear la categoría.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private async void BtnCatDelete_Click(object sender, EventArgs e)
    {
        if (!_selectedCatId.HasValue) return;

        var confirm = MessageBox.Show(
            $"¿Eliminar la categoría '{_txtCatName.Text}'?\n" +
            "Esto fallará si tiene productos asociados.",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        var ok = await _apiService.DeleteCategoryAsync(_selectedCatId.Value);
        if (ok)
        {
            MessageBox.Show("Categoría eliminada.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarFormCat();
            await CargarCategorias();
        }
        else
        {
            MessageBox.Show(
                "No se pudo eliminar. Asegúrese de que no tenga productos asignados.",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
