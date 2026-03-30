using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaRestaurante.Services; // 🔥 IMPORTANTE

namespace Sistemarestaurante
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CrearUI();

            // 🔥 LLAMAR A LA API AL INICIAR
            CargarProductos();
        }

        // 🔥 MÉTODO QUE LLAMA LA API
        private async void CargarProductos()
        {
            try
            {
                ApiService api = new ApiService();

                var productos = await api.ObtenerProductos();

                foreach (var p in productos)
                {
                    MessageBox.Show($"{p.Nombre} - {p.Precio}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la API: " + ex.Message);
            }
        }

        private void CrearUI()
        {
            this.Text = "Sistema Restaurante";
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(240, 240, 240);

            // SIDEBAR
            Panel sidebar = new Panel();
            sidebar.BackColor = Color.FromArgb(0, 102, 204);
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 200;
            this.Controls.Add(sidebar);

            string[] menu = { "Inicio", "Ventas", "Inventario", "Usuarios", "Reportes", "Configuración" };

            int top = 80;

            foreach (string item in menu)
            {
                Button btn = new Button();
                btn.Text = item;
                btn.Size = new Size(180, 40);
                btn.Location = new Point(10, top);
                btn.FlatStyle = FlatStyle.Flat;
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(0, 102, 204);
                btn.FlatAppearance.BorderSize = 0;

                if (item == "Ventas")
                {
                    btn.Click += (s, e) =>
                    {
                        MessageBox.Show("Abriendo Ventas...");
                        new VentasForm().ShowDialog();
                    };
                }

                if (item == "Reportes")
                {
                    btn.Click += (s, e) =>
                    {
                        MessageBox.Show("Abriendo Reportes...");
                        ReportesForm rpt = new ReportesForm();
                        rpt.ShowDialog();
                    };
                }

                sidebar.Controls.Add(btn);
                top += 50;
            }

            // BOTÓN PRUEBA
            Button prueba = new Button();
            prueba.Text = "ABRIR REPORTES (PRUEBA)";
            prueba.Size = new Size(250, 50);
            prueba.Location = new Point(300, 550);

            prueba.Click += (s, e) =>
            {
                MessageBox.Show("Botón de prueba funcionando");
                new ReportesForm().ShowDialog();
            };

            this.Controls.Add(prueba);

            // TOPBAR
            Panel topbar = new Panel();
            topbar.BackColor = Color.White;
            topbar.Location = new Point(200, 0);
            topbar.Size = new Size(1000, 60);
            this.Controls.Add(topbar);

            Label titulo = new Label();
            titulo.Text = "Panel Principal";
            titulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titulo.Location = new Point(20, 15);
            titulo.AutoSize = true;
            topbar.Controls.Add(titulo);

            Label usuario = new Label();
            usuario.Text = "Usuario: Administrador | Fecha: 14/10/2023";
            usuario.Location = new Point(550, 20);
            usuario.AutoSize = true;
            topbar.Controls.Add(usuario);

            Button actualizar = new Button();
            actualizar.Text = "Actualizar";
            actualizar.Location = new Point(850, 15);

            // 🔥 BOTÓN PARA VOLVER A CARGAR PRODUCTOS
            actualizar.Click += (s, e) =>
            {
                CargarProductos();
            };

            topbar.Controls.Add(actualizar);

            // TARJETAS
            CrearCard("Mesas Ocupadas", "8/20", "Ocupación: 40%", 230, 80);
            CrearCard("Pedidos Pendientes", "12", "En cocina", 480, 80);
            CrearCard("Ventas del Día", "RD$ 24,500", "Total facturado", 730, 80);

            // ACCESOS RAPIDOS
            Label accesos = new Label();
            accesos.Text = "Accesos Rápidos";
            accesos.Location = new Point(230, 230);
            accesos.AutoSize = true;
            this.Controls.Add(accesos);

            CrearBotonRapido("Nueva Venta", 230, 260);
            CrearBotonRapido("Registrar Cliente", 380, 260);
            CrearBotonRapido("Revisar Stock", 530, 260);
            CrearBotonRapido("Configuración", 680, 260);

            // AVISOS
            Panel aviso1 = new Panel();
            aviso1.BackColor = Color.Khaki;
            aviso1.Size = new Size(900, 40);
            aviso1.Location = new Point(230, 350);

            Label lbl1 = new Label();
            lbl1.Text = "Inventario bajo: Cerveza Presidente Light (5 unidades restantes)";
            lbl1.Location = new Point(10, 10);
            lbl1.AutoSize = true;

            aviso1.Controls.Add(lbl1);
            this.Controls.Add(aviso1);

            Panel aviso2 = new Panel();
            aviso2.BackColor = Color.LightBlue;
            aviso2.Size = new Size(900, 40);
            aviso2.Location = new Point(230, 400);

            Label lbl2 = new Label();
            lbl2.Text = "Cierre de caja de ayer completado correctamente";
            lbl2.Location = new Point(10, 10);
            lbl2.AutoSize = true;

            aviso2.Controls.Add(lbl2);
            this.Controls.Add(aviso2);
        }

        private void CrearCard(string titulo, string valor, string sub, int x, int y)
        {
            Panel card = new Panel();
            card.Size = new Size(220, 120);
            card.Location = new Point(x, y);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label t = new Label();
            t.Text = titulo;
            t.Location = new Point(10, 10);
            t.AutoSize = true;

            Label v = new Label();
            v.Text = valor;
            v.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            v.Location = new Point(10, 40);
            v.AutoSize = true;

            Label s = new Label();
            s.Text = sub;
            s.Location = new Point(10, 80);
            s.AutoSize = true;

            card.Controls.Add(t);
            card.Controls.Add(v);
            card.Controls.Add(s);

            this.Controls.Add(card);
        }

        private void CrearBotonRapido(string texto, int x, int y)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Size = new Size(130, 60);
            btn.Location = new Point(x, y);
            this.Controls.Add(btn);
        }
    }
}