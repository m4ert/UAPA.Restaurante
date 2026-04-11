using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.Enums;
using System.Drawing;
using System.Windows.Forms;

namespace Restaurant.Client.Features.Kitchen;

/// <summary>
/// Kitchen Display System (KDS).
/// Shows active orders (Pending and InPreparation) to kitchen staff.
/// Auto-refreshes every 30 seconds.
/// Accessible to: KitchenStaff, Administrator.
/// </summary>
public class KitchenDisplayForm : Form
{
    private readonly IApiService    _apiService;
    private readonly SessionContext _session;

    private Panel       _pnlOrders  = null!;
    private Label       _lblLast    = null!;
    private System.Windows.Forms.Timer _refreshTimer = null!;

    public KitchenDisplayForm(IApiService apiService, SessionContext session)
    {
        _apiService = apiService;
        _session    = session;
        InitializeComponent();
        _ = CargarPedidos();
        StartAutoRefresh();
    }

    private void InitializeComponent()
    {
        this.Text          = "Vista de Cocina — Kitchen Display";
        this.Size          = new Size(1100, 680);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor     = Color.FromArgb(30, 30, 30);

        // ── Top bar ───────────────────────────────────────────────────────────
        Panel topBar = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 56,
            BackColor = Color.FromArgb(45, 45, 45)
        };

        Label title = new Label
        {
            Text      = "COCINA — Pedidos Activos",
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(16, 14),
            AutoSize  = true
        };

        _lblLast = new Label
        {
            Text      = "",
            ForeColor = Color.LightGray,
            Location  = new Point(480, 20),
            AutoSize  = true
        };

        Button btnRefresh = new Button
        {
            Text      = "Actualizar",
            Location  = new Point(950, 12),
            Size      = new Size(120, 34),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(0, 122, 204)
        };
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Click += async (_, _) => await CargarPedidos();

        topBar.Controls.AddRange(new Control[] { title, _lblLast, btnRefresh });

        // ── Orders panel (scrollable) ─────────────────────────────────────────
        _pnlOrders = new Panel
        {
            Dock       = DockStyle.Fill,
            AutoScroll = true,
            BackColor  = Color.FromArgb(30, 30, 30),
            Padding    = new Padding(12)
        };

        this.Controls.Add(_pnlOrders);
        this.Controls.Add(topBar);
    }

    // ── Data ──────────────────────────────────────────────────────────────────

    private async Task CargarPedidos()
    {
        try
        {
            var orders = await _apiService.GetKitchenOrdersAsync();
            RenderizarPedidos(orders);
            _lblLast.Text = $"Última actualización: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            _lblLast.Text      = $"Error: {ex.Message}";
            _lblLast.ForeColor = Color.OrangeRed;
        }
    }

    private void RenderizarPedidos(List<PendingOrderResponseDto> orders)
    {
        _pnlOrders.Controls.Clear();

        if (orders.Count == 0)
        {
            var lblEmpty = new Label
            {
                Text      = "Sin pedidos activos en cocina",
                Font      = new Font("Segoe UI", 16),
                ForeColor = Color.LightGreen,
                AutoSize  = true,
                Location  = new Point(50, 50)
            };
            _pnlOrders.Controls.Add(lblEmpty);
            return;
        }

        int x = 8, y = 8;
        int cardWidth = 340, cardHeight = 260, margin = 14;

        foreach (var order in orders)
        {
            var card = CrearTarjetaPedido(order);
            card.Location = new Point(x, y);
            _pnlOrders.Controls.Add(card);

            x += cardWidth + margin;
            if (x + cardWidth > _pnlOrders.ClientSize.Width - 20)
            {
                x  = 8;
                y += cardHeight + margin;
            }
        }
    }

    // ── Order card ────────────────────────────────────────────────────────────

    private Panel CrearTarjetaPedido(PendingOrderResponseDto order)
    {
        bool isPending       = order.Status == OrderStatus.Pending.ToString();
        bool isInPreparation = order.Status == OrderStatus.InPreparation.ToString();

        Color headerColor = isPending
            ? Color.FromArgb(180, 80, 0)           // orange — waiting
            : Color.FromArgb(0, 100, 170);           // blue — in preparation

        Panel card = new Panel
        {
            Size      = new Size(340, 260),
            BackColor = Color.FromArgb(50, 50, 50),
            Padding   = new Padding(0)
        };

        // Header
        Panel header = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 50,
            BackColor = headerColor
        };

        Label lblTable = new Label
        {
            Text      = order.TableName,
            Font      = new Font("Segoe UI", 13, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(10, 6),
            AutoSize  = true
        };

        Label lblStatus = new Label
        {
            Text      = isPending ? "Pendiente" : "En Preparación",
            ForeColor = Color.WhiteSmoke,
            Location  = new Point(10, 28),
            AutoSize  = true
        };

        Label lblTime = new Label
        {
            Text      = order.Stamp.ToLocalTime().ToString("HH:mm"),
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(265, 14),
            AutoSize  = true
        };

        header.Controls.AddRange(new Control[] { lblTable, lblStatus, lblTime });
        card.Controls.Add(header);

        // Waiter info
        Label lblWaiter = new Label
        {
            Text      = $"Mesero: {order.WaiterName}",
            ForeColor = Color.LightGray,
            Location  = new Point(10, 58),
            AutoSize  = true
        };
        card.Controls.Add(lblWaiter);

        // Items
        int itemY = 78;
        foreach (var detail in order.Details.Take(5))
        {
            Label lblItem = new Label
            {
                Text      = $"• {detail.Quantity}x  {detail.ProductName}",
                ForeColor = Color.White,
                Location  = new Point(10, itemY),
                AutoSize  = true
            };
            card.Controls.Add(lblItem);
            itemY += 22;
        }

        if (order.Details.Count > 5)
        {
            card.Controls.Add(new Label
            {
                Text      = $"  ... +{order.Details.Count - 5} ítems más",
                ForeColor = Color.Gray,
                Location  = new Point(10, itemY),
                AutoSize  = true
            });
        }

        // Action buttons
        Panel btnPanel = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 46,
            BackColor = Color.FromArgb(40, 40, 40)
        };

        if (isPending)
        {
            var btnPrep = new Button
            {
                Text      = "En Preparación",
                Location  = new Point(8, 7),
                Size      = new Size(152, 32),
                BackColor = Color.FromArgb(0, 140, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrep.FlatAppearance.BorderSize = 0;
            btnPrep.Click += async (_, _) =>
            {
                var ok = await _apiService.UpdateOrderStatusAsync(order.Id, OrderStatus.InPreparation.ToString());
                if (ok) await CargarPedidos();
            };
            btnPanel.Controls.Add(btnPrep);
        }

        if (isInPreparation)
        {
            var btnReady = new Button
            {
                Text      = "Listo para Servir",
                Location  = new Point(8, 7),
                Size      = new Size(165, 32),
                BackColor = Color.FromArgb(30, 160, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReady.FlatAppearance.BorderSize = 0;
            btnReady.Click += async (_, _) =>
            {
                var ok = await _apiService.UpdateOrderStatusAsync(order.Id, OrderStatus.Ready.ToString());
                if (ok) await CargarPedidos();
            };
            btnPanel.Controls.Add(btnReady);
        }

        card.Controls.Add(btnPanel);
        return card;
    }

    // ── Auto-refresh ──────────────────────────────────────────────────────────

    private void StartAutoRefresh()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
        _refreshTimer.Tick += async (_, _) => await CargarPedidos();
        _refreshTimer.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _refreshTimer.Stop();
        _refreshTimer.Dispose();
        base.OnFormClosed(e);
    }
}
