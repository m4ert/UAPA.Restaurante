using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Users;
using Restaurant.Shared.Enums;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Users;

public class UsuariosForm : Form
{
    private readonly IApiService _apiService;
    private DataGridView dgvUsers;
    private TextBox txtFullName, txtUsername, txtPassword;
    private ComboBox cmbRole;
    private Button btnSave, btnDelete;

    public UsuariosForm(IApiService apiService)
    {
        _apiService = apiService;
        InitializeComponent();
        CargarUsuarios();
    }

    private void InitializeComponent()
    {
        this.Text = "Gestión de Usuarios";
        this.Size = new Size(800, 500);
        this.StartPosition = FormStartPosition.CenterParent;

        Panel pnlInput = new Panel() { Dock = DockStyle.Left, Width = 250, Padding = new Padding(10) };
        
        Label lblName = new Label() { Text = "Nombre Completo:", Dock = DockStyle.Top, Height = 20 };
        txtFullName = new TextBox() { Dock = DockStyle.Top };
        
        Label lblUser = new Label() { Text = "Usuario:", Dock = DockStyle.Top, Height = 20 };
        txtUsername = new TextBox() { Dock = DockStyle.Top };
        
        Label lblPass = new Label() { Text = "Contraseña:", Dock = DockStyle.Top, Height = 20 };
        txtPassword = new TextBox() { Dock = DockStyle.Top, PasswordChar = '*' };
        
        Label lblRole = new Label() { Text = "Rol:", Dock = DockStyle.Top, Height = 20 };
        cmbRole = new ComboBox() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbRole.DataSource = Enum.GetValues(typeof(UserRole));

        btnSave = new Button() { Text = "Guardar Usuario", Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 20, 0, 0) };
        btnSave.Click += BtnSave_Click;

        btnDelete = new Button() { Text = "Eliminar Seleccionado", Dock = DockStyle.Bottom, Height = 40 };
        btnDelete.Click += BtnDelete_Click;

        pnlInput.Controls.AddRange(new Control[] { btnSave, cmbRole, lblRole, txtPassword, lblPass, txtUsername, lblUser, txtFullName, lblName, btnDelete });

        dgvUsers = new DataGridView() 
        { 
            Dock = DockStyle.Fill, 
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ReadOnly = true,
            AllowUserToAddRows = false
        };

        this.Controls.Add(dgvUsers);
        this.Controls.Add(pnlInput);
    }

    private async void CargarUsuarios()
    {
        var users = await _apiService.GetUsersAsync();
        dgvUsers.DataSource = users;
    }

    private async void BtnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show("Por favor complete los campos obligatorios.");
            return;
        }

        var request = new CreateUserRequestDto(
            txtFullName.Text,
            txtUsername.Text,
            txtPassword.Text,
            (UserRole)cmbRole.SelectedItem
        );

        var success = await _apiService.CreateUserAsync(request);
        if (success)
        {
            MessageBox.Show("Usuario creado con éxito.");
            CargarUsuarios();
            txtFullName.Clear(); txtUsername.Clear(); txtPassword.Clear();
        }
        else
        {
            MessageBox.Show("Error al crear el usuario.");
        }
    }

    private async void BtnDelete_Click(object sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.DataBoundItem is UserResponseDto user)
        {
            if (MessageBox.Show($"¿Eliminar a {user.Username}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var success = await _apiService.DeleteUserAsync(user.UserId);
                if (success)
                {
                    MessageBox.Show("Usuario eliminado.");
                    CargarUsuarios();
                }
            }
        }
    }
}
