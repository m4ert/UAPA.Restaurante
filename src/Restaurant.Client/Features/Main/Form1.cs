using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant.Client.Services;
using Restaurant.Client.Features.Sales;
using Restaurant.Client.Features.Admin;

namespace Restaurant.Client.Features.Main;

public partial class Form1 : Form
{
    private readonly IApiService      _apiService;
    private readonly SessionContext   _session;
    private readonly PdfReportService _pdfService;

    // Labels de las tarjetas del dashboard (se actualizan tras llamadas a la API)
    private Label _lblMesasValor;
    private Label _lblMesasSub;
    private Label _lblPedidosValor;
    private Label _lblVentasValor;

    // Label de usuario en la topbar
    private Label _lblUsuario;

    public Form1(IApiService apiService, SessionContext session, PdfReportService pdfService)
    {
        _apiService = apiService;
        _session    = session;
        _pdfService = pdfService;
        InitializeComponent();
        CrearUI();

        // Cargar datos dinámicos al inicializar
        CargarDashboard();
    }

    // ── Dashboard ─────────────────────────────────────────────────────────────

    private async void CargarDashboard()
    {
        try
        {
            // Mesas
            var todasLasMesas = await _apiService.GetAllTablesAsync();
            int total   = todasLasMesas.Count;
            int ocupadas = todasLasMesas.Count(t =>
                t.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase));
            double pct  = total > 0 ? (ocupadas * 100.0 / total) : 0;

            _lblMesasValor.Text = $"{ocupadas}/{total}";
            _lblMesasSub.Text   = $"Ocupación: {pct:N0}%";

            // Pedidos pendientes
            var pendientes     = await _apiService.GetPendingOrdersAsync();
            _lblPedidosValor.Text = pendientes.Count.ToString();

            // Ventas del día
            var ventasTotal    = await _apiService.GetDailySalesTotalAsync();
            _lblVentasValor.Text = $"RD$ {ventasTotal:N0}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error cargando dashboard: " + ex.Message);
        }
    }

    // ── Construcción de UI ────────────────────────────────────────────────────

    private void CrearUI()
    {
        this.Text      = "Sistema Restaurante";
        this.Size      = new Size(1200, 700);
        this.BackColor = Color.FromArgb(240, 240, 240);

        // SIDEBAR
        Panel sidebar = new Panel();
        sidebar.BackColor = Color.FromArgb(0, 102, 204);
        sidebar.Dock      = DockStyle.Left;
        sidebar.Width     = 200;
        this.Controls.Add(sidebar);

        string[] menu = { "Inicio", "Ventas", "Inventario", "Usuarios", "Reportes", "Configuración" };

        int top = 80;

        foreach (string item in menu)
        {
            Button btn = new Button();
            btn.Text                       = item;
            btn.Size                       = new Size(180, 40);
            btn.Location                   = new Point(10, top);
            btn.FlatStyle                  = FlatStyle.Flat;
            btn.ForeColor                  = Color.White;
            btn.BackColor                  = Color.FromArgb(0, 102, 204);
            btn.FlatAppearance.BorderSize  = 0;

            if (item == "Inventario")
            {
                btn.Click += (s, e) =>
                    new Restaurant.Client.Features.Products.InventarioForm(_apiService, _pdfService).ShowDialog();
            }

            if (item == "Usuarios")
            {
                btn.Click += (s, e) =>
                    new Restaurant.Client.Features.Users.UsuariosForm(_apiService).ShowDialog();
            }

            if (item == "Ventas")
            {
                btn.Click += (s, e) =>
                {
                    // Pasar el servicio inyectado y la sesión activa
                    new VentasForm(_apiService, _session, _pdfService).ShowDialog();

                    // Refrescar dashboard al volver (pudo haber nuevas ventas)
                    CargarDashboard();
                };
            }

            if (item == "Reportes")
            {
                btn.Click += (s, e) =>
                    new ReportesForm(_apiService, _session, _pdfService).ShowDialog();
            }

            sidebar.Controls.Add(btn);
            top += 50;
        }

        // TOPBAR
        Panel topbar = new Panel();
        topbar.BackColor = Color.White;
        topbar.Location  = new Point(200, 0);
        topbar.Size      = new Size(1000, 60);
        this.Controls.Add(topbar);

        Label titulo = new Label();
        titulo.Text     = "Panel Principal";
        titulo.Font     = new Font("Segoe UI", 14, FontStyle.Bold);
        titulo.Location = new Point(20, 15);
        titulo.AutoSize = true;
        topbar.Controls.Add(titulo);

        // Usuario y fecha desde la sesión real
        _lblUsuario = new Label();
        _lblUsuario.Text     = $"Usuario: {_session.UserFullName} | {DateTime.Now:dd/MM/yyyy}";
        _lblUsuario.Location = new Point(450, 20);
        _lblUsuario.AutoSize = true;
        topbar.Controls.Add(_lblUsuario);

        Button actualizar = new Button();
        actualizar.Text     = "Actualizar";
        actualizar.Location = new Point(870, 15);
        actualizar.Click   += (s, e) => CargarDashboard();
        topbar.Controls.Add(actualizar);

        // TARJETAS — se guarda referencia a los labels para actualizar dinámicamente
        (_lblMesasValor,   _lblMesasSub)  = CrearCard("Mesas Ocupadas",    "...", "Cargando...",    230, 80);
        (_lblPedidosValor, _)             = CrearCard("Pedidos Pendientes", "...", "En cocina",     480, 80);
        (_lblVentasValor,  _)             = CrearCard("Ventas del Día",     "...", "Total facturado", 730, 80);

        // ACCESOS RÁPIDOS
        Label accesos = new Label();
        accesos.Text     = "Accesos Rápidos";
        accesos.Location = new Point(230, 230);
        accesos.AutoSize = true;
        this.Controls.Add(accesos);

        CrearBotonRapido("Nueva Venta",        230, 260);
        CrearBotonRapido("Registrar Cliente",  380, 260);
        CrearBotonRapido("Revisar Stock",      530, 260);
        CrearBotonRapido("Configuración",      680, 260);

        // AVISOS — se mantienen como placeholders (conectar a NotificationsController)
        Panel aviso1 = new Panel();
        aviso1.BackColor = Color.Khaki;
        aviso1.Size      = new Size(900, 40);
        aviso1.Location  = new Point(230, 350);

        Label lbl1 = new Label();
        lbl1.Text     = "⚠ Inventario: conectar a GET api/Notifications para mostrar alertas dinámicas";
        lbl1.Location = new Point(10, 10);
        lbl1.AutoSize = true;

        aviso1.Controls.Add(lbl1);
        this.Controls.Add(aviso1);

        Panel aviso2 = new Panel();
        aviso2.BackColor = Color.LightBlue;
        aviso2.Size      = new Size(900, 40);
        aviso2.Location  = new Point(230, 400);

        Label lbl2 = new Label();
        lbl2.Text     = "ℹ Notificaciones del sistema cargando...";
        lbl2.Location = new Point(10, 10);
        lbl2.AutoSize = true;

        aviso2.Controls.Add(lbl2);
        this.Controls.Add(aviso2);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Crea una tarjeta en el dashboard y devuelve referencias a los labels
    /// de valor y subtítulo para poder actualizarlos dinámicamente.
    /// </summary>
    private (Label lblValor, Label lblSub) CrearCard(string titulo, string valor, string sub, int x, int y)
    {
        Panel card = new Panel();
        card.Size        = new Size(220, 120);
        card.Location    = new Point(x, y);
        card.BackColor   = Color.White;
        card.BorderStyle = BorderStyle.FixedSingle;

        Label t = new Label();
        t.Text     = titulo;
        t.Location = new Point(10, 10);
        t.AutoSize = true;

        Label v = new Label();
        v.Text     = valor;
        v.Font     = new Font("Segoe UI", 18, FontStyle.Bold);
        v.Location = new Point(10, 40);
        v.AutoSize = true;

        Label s = new Label();
        s.Text     = sub;
        s.Location = new Point(10, 80);
        s.AutoSize = true;

        card.Controls.Add(t);
        card.Controls.Add(v);
        card.Controls.Add(s);
        this.Controls.Add(card);

        return (v, s);
    }

    private void CrearBotonRapido(string texto, int x, int y)
    {
        Button btn = new Button();
        btn.Text     = texto;
        btn.Size     = new Size(130, 60);
        btn.Location = new Point(x, y);
        this.Controls.Add(btn);
    }
}