using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Auth;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Auth;

public class LoginForm : Form
{
    private readonly IApiService _apiService;
    private readonly SessionContext _session;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;

    public LoginForm(IApiService apiService, SessionContext session)
    {
        _apiService = apiService;
        _session    = session;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Acceso al Sistema";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        Label lblTitle = new Label()
        {
            Text = "Restaurante - Login",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Location = new Point(50, 30),
            AutoSize = true
        };

        Label lblUser = new Label() { Text = "Usuario:", Location = new Point(50, 80), AutoSize = true };
        txtUsername = new TextBox() { Location = new Point(50, 100), Width = 280 };

        Label lblPass = new Label() { Text = "Contraseña:", Location = new Point(50, 140), AutoSize = true };
        txtPassword = new TextBox() { Location = new Point(50, 160), Width = 280, PasswordChar = '*' };

        btnLogin = new Button()
        {
            Text = "Iniciar Sesión",
            Location = new Point(50, 210),
            Size = new Size(280, 40),
            BackColor = Color.FromArgb(0, 102, 204),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnLogin.Click += BtnLogin_Click;

        this.Controls.AddRange(new Control[] { lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin });
    }

    private async void BtnLogin_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Por favor, ingrese usuario y contraseña.");
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            var request  = new LoginRequestDto(txtUsername.Text, txtPassword.Text);
            var response = await _apiService.LoginAsync(request);

            if (response != null)
            {
                // Guardar sesión para uso en toda la aplicación
                _session.SetSession(response);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Credenciales incorrectas.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error de conexión: " + ex.Message);
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }
}
