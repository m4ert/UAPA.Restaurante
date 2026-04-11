using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant.Client.Services;
using Restaurant.Client.Features.Sales;
using Restaurant.Client.Features.Admin;
using Restaurant.Client.Features.Kitchen;
using Restaurant.Client.Features.Products;
using Restaurant.Shared.DTOs.Notifications;
using Restaurant.Shared.Enums;

namespace Restaurant.Client.Features.Main;

public partial class Form1 : Form
{
    private readonly IApiService      _apiService;
    private readonly SessionContext   _session;
    private readonly PdfReportService _pdfService;

    // Dashboard labels (updated after API calls)
    private Label _lblMesasValor   = null!;
    private Label _lblMesasSub     = null!;
    private Label _lblPedidosValor = null!;
    private Label _lblVentasValor  = null!;

    // Notification panel
    private FlowLayoutPanel _pnlNotificaciones = null!;

    private Label _lblUsuario = null!;

    public Form1(IApiService apiService, SessionContext session, PdfReportService pdfService)
    {
        _apiService = apiService;
        _session    = session;
        _pdfService = pdfService;
        InitializeComponent();
        CrearUI();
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
            var pendientes = await _apiService.GetPendingOrdersAsync();
            _lblPedidosValor.Text = pendientes.Count.ToString();

            // Ventas del día
            var ventasTotal = await _apiService.GetDailySalesTotalAsync();
            _lblVentasValor.Text = $"RD$ {ventasTotal:N0}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error cargando dashboard: " + ex.Message);
        }

        await CargarNotificaciones();
    }

    private async System.Threading.Tasks.Task CargarNotificaciones()
    {
        try
        {
            var notificaciones = await _apiService.GetNotificationsAsync();
            _pnlNotificaciones.Controls.Clear();

            foreach (var n in notificaciones)
            {
                Color bg = n.Level switch
                {
                    NotificationLevel.Error   => Color.FromArgb(200, 50, 50),
                    NotificationLevel.Warning => Color.FromArgb(200, 140, 0),
                    NotificationLevel.Success => Color.FromArgb(40, 140, 60),
                    _                         => Color.FromArgb(0, 100, 170)
                };

                string icon = n.Level switch
                {
                    NotificationLevel.Error   => "🔴",
                    NotificationLevel.Warning => "⚠",
                    NotificationLevel.Success => "✅",
                    _                         => "ℹ"
                };

                Panel pill = new Panel
                {
                    BackColor = bg,
                    Margin    = new Padding(0, 0, 0, 6),
                    Padding   = new Padding(10, 6, 10, 6),
                    AutoSize  = true
                };

                Label msg = new Label
                {
                    Text      = $"{icon}  {n.Message}",
                    ForeColor = Color.White,
                    AutoSize  = true
                };

                pill.Controls.Add(msg);
                pill.Size = new Size(880, msg.PreferredHeight + 14);
                _pnlNotificaciones.Controls.Add(pill);
            }
        }
        catch
        {
            // Silently fail — notifications are non-critical
        }
    }

    // ── UI Construction ───────────────────────────────────────────────────────

    private void CrearUI()
    {
        this.Text      = "Sistema Restaurante";
        this.Size      = new Size(1200, 700);
        this.BackColor = Color.FromArgb(240, 240, 240);

        // ── SIDEBAR ────────────────────────────────────────────────────────────
        Panel sidebar = new Panel
        {
            BackColor = Color.FromArgb(0, 102, 204),
            Dock      = DockStyle.Left,
            Width     = 200
        };

        // Role label at the top of sidebar
        Label lblRol = new Label
        {
            Text      = $"Rol: {_session.UserRole}",
            ForeColor = Color.FromArgb(180, 220, 255),
            Location  = new Point(10, 10),
            AutoSize  = true
        };
        sidebar.Controls.Add(lblRol);

        // Menu items with role restrictions
        var menuItems = new List<(string Text, UserRole[] AllowedRoles, Action OnClick)>
        {
            ("Inicio",        [UserRole.Administrator, UserRole.Cashier, UserRole.Server, UserRole.KitchenStaff],
                              () => { }),
            ("Ventas",        [UserRole.Administrator, UserRole.Cashier, UserRole.Server],
                              AbrirVentas),
            ("Inventario",    [UserRole.Administrator],
                              AbrirInventario),
            ("Cocina",        [UserRole.Administrator, UserRole.KitchenStaff],
                              AbrirCocina),
            ("Usuarios",      [UserRole.Administrator],
                              AbrirUsuarios),
            ("Reportes",      [UserRole.Administrator, UserRole.Cashier],
                              AbrirReportes),
            ("Configuración", [UserRole.Administrator],
                              AbrirConfiguracion),
        };

        int top = 80;
        foreach (var (text, allowedRoles, onClick) in menuItems)
        {
            bool hasAccess = _session.HasRole(allowedRoles);

            Button btn = new Button
            {
                Text                      = text,
                Size                      = new Size(180, 40),
                Location                  = new Point(10, top),
                FlatStyle                 = FlatStyle.Flat,
                ForeColor                 = hasAccess ? Color.White : Color.FromArgb(130, 180, 230),
                BackColor                 = Color.FromArgb(0, 102, 204),
                Enabled                   = hasAccess,
                Tag                       = text
            };
            btn.FlatAppearance.BorderSize = 0;

            if (hasAccess)
            {
                var action = onClick; // capture for closure
                btn.Click += (_, _) => action();
                btn.MouseEnter += (_, _) => btn.BackColor = Color.FromArgb(0, 80, 170);
                btn.MouseLeave += (_, _) => btn.BackColor = Color.FromArgb(0, 102, 204);
            }

            sidebar.Controls.Add(btn);
            top += 50;
        }

        this.Controls.Add(sidebar);

        // ── TOPBAR ─────────────────────────────────────────────────────────────
        Panel topbar = new Panel
        {
            BackColor = Color.White,
            Location  = new Point(200, 0),
            Size      = new Size(1000, 60)
        };
        this.Controls.Add(topbar);

        Label titulo = new Label
        {
            Text     = "Panel Principal",
            Font     = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(20, 15),
            AutoSize = true
        };
        topbar.Controls.Add(titulo);

        _lblUsuario = new Label
        {
            Text     = $"Usuario: {_session.UserFullName} | {DateTime.Now:dd/MM/yyyy}",
            Location = new Point(380, 20),
            AutoSize = true
        };
        topbar.Controls.Add(_lblUsuario);

        Button actualizar = new Button
        {
            Text     = "Actualizar",
            Location = new Point(850, 15)
        };
        actualizar.Click += (_, _) => CargarDashboard();
        topbar.Controls.Add(actualizar);

        // ── CARDS ──────────────────────────────────────────────────────────────
        (_lblMesasValor,   _lblMesasSub) = CrearCard("Mesas Ocupadas",    "...", "Cargando...",     230, 80);
        (_lblPedidosValor, _)            = CrearCard("Pedidos Pendientes", "...", "En cocina",       480, 80);
        (_lblVentasValor,  _)            = CrearCard("Ventas del Día",     "...", "Total facturado", 730, 80);

        // ── ACCESOS RÁPIDOS ────────────────────────────────────────────────────
        Label accesos = new Label
        {
            Text     = "Accesos Rápidos",
            Font     = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(230, 230),
            AutoSize = true
        };
        this.Controls.Add(accesos);

        CrearBotonRapido("🧾 Nueva Venta",    230, 260,
            _session.HasRole(UserRole.Administrator, UserRole.Cashier, UserRole.Server)
                ? AbrirVentas : null);

        CrearBotonRapido("📦 Revisar Stock",  380, 260,
            _session.HasRole(UserRole.Administrator)
                ? AbrirInventario : null);

        CrearBotonRapido("🍳 Cocina",         530, 260,
            _session.HasRole(UserRole.Administrator, UserRole.KitchenStaff)
                ? AbrirCocina : null);

        CrearBotonRapido("⚙ Configuración",  680, 260,
            _session.HasRole(UserRole.Administrator)
                ? AbrirConfiguracion : null);

        // ── NOTIFICACIONES ─────────────────────────────────────────────────────
        Label lblNotifTitle = new Label
        {
            Text     = "Notificaciones del Sistema",
            Font     = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(230, 355),
            AutoSize = true
        };
        this.Controls.Add(lblNotifTitle);

        _pnlNotificaciones = new FlowLayoutPanel
        {
            Location      = new Point(230, 382),
            Size          = new Size(920, 240),
            AutoScroll    = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents  = false,
            BackColor     = Color.FromArgb(240, 240, 240)
        };
        this.Controls.Add(_pnlNotificaciones);
    }

    // ── Navigation actions ────────────────────────────────────────────────────

    private void AbrirVentas()
    {
        new VentasForm(_apiService, _session, _pdfService).ShowDialog();
        CargarDashboard();
    }

    private void AbrirInventario() =>
        new InventarioForm(_apiService, _pdfService).ShowDialog();

    private void AbrirCocina() =>
        new KitchenDisplayForm(_apiService, _session).ShowDialog();

    private void AbrirUsuarios() =>
        new Restaurant.Client.Features.Users.UsuariosForm(_apiService).ShowDialog();

    private void AbrirReportes() =>
        new ReportesForm(_apiService, _session, _pdfService).ShowDialog();

    private void AbrirConfiguracion() =>
        new ConfiguracionForm(_apiService, _session).ShowDialog();

    // ── Helpers ───────────────────────────────────────────────────────────────

    private (Label lblValor, Label lblSub) CrearCard(string titulo, string valor, string sub, int x, int y)
    {
        Panel card = new Panel
        {
            Size        = new Size(220, 120),
            Location    = new Point(x, y),
            BackColor   = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        Label t = new Label { Text = titulo, Location = new Point(10, 10),  AutoSize = true };
        Label v = new Label { Text = valor,  Font = new Font("Segoe UI", 18, FontStyle.Bold),
                              Location = new Point(10, 35), AutoSize = true };
        Label s = new Label { Text = sub,    Location = new Point(10, 82),  AutoSize = true,
                              ForeColor = Color.DimGray };

        card.Controls.AddRange(new Control[] { t, v, s });
        this.Controls.Add(card);
        return (v, s);
    }

    private void CrearBotonRapido(string texto, int x, int y, Action? onClick)
    {
        Button btn = new Button
        {
            Text     = texto,
            Size     = new Size(130, 60),
            Location = new Point(x, y),
            Enabled  = onClick != null
        };

        if (onClick != null)
            btn.Click += (_, _) => onClick();

        this.Controls.Add(btn);
    }
}