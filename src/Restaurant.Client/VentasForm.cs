using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sistemarestaurante
{
    public class VentasForm : Form
    {
        DataGridView tabla;
        Label lblSubtotal, lblITBIS, lblPropina, lblTotal;
        TextBox txtBuscar;

        public VentasForm()
        {
            this.Text = "Ventas";
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(240, 240, 240);

            CrearUI();
        }

        private void CrearUI()
        {
            // ===== MESAS =====
            Panel panelMesas = new Panel();
            panelMesas.Location = new Point(20, 20);
            panelMesas.Size = new Size(300, 500);
            panelMesas.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panelMesas);

            int x = 20, y = 20;

            for (int i = 1; i <= 9; i++)
            {
                Button mesa = new Button();
                mesa.Text = "Mesa " + i;
                mesa.Size = new Size(80, 80);
                mesa.Location = new Point(x, y);

                if (i == 2 || i == 6)
                {
                    mesa.BackColor = Color.LightCoral;
                    mesa.Text += "\n(Ocupada)";
                }
                else
                {
                    mesa.BackColor = Color.LightGray;
                }

                panelMesas.Controls.Add(mesa);

                x += 90;
                if (i % 3 == 0)
                {
                    x = 20;
                    y += 90;
                }
            }

            // ===== BUSCAR PRODUCTO =====
            Label lblBuscar = new Label();
            lblBuscar.Text = "Buscar Producto:";
            lblBuscar.Location = new Point(20, 540);
            this.Controls.Add(lblBuscar);

            txtBuscar = new TextBox();
            txtBuscar.Location = new Point(20, 560);
            txtBuscar.Width = 200;
            this.Controls.Add(txtBuscar);

            Button btnBuscar = new Button();
            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(230, 558);
            btnBuscar.Click += BuscarProducto;
            this.Controls.Add(btnBuscar);

            // ===== TABLA =====
            tabla = new DataGridView();
            tabla.Location = new Point(350, 50);
            tabla.Size = new Size(800, 300);
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tabla.Columns.Add("#", "#");
            tabla.Columns.Add("Producto", "Producto");
            tabla.Columns.Add("Precio", "Precio");
            tabla.Columns.Add("Cant", "Cant.");
            tabla.Columns.Add("Total", "Total");

            this.Controls.Add(tabla);

            // ===== BOTONES SUPERIORES =====
            Button btnAgregar = new Button();
            btnAgregar.Text = "Agregar Producto";
            btnAgregar.Location = new Point(350, 10);
            btnAgregar.Click += AgregarProducto;
            this.Controls.Add(btnAgregar);

            Button btnQuitar = new Button();
            btnQuitar.Text = "Quitar Item";
            btnQuitar.Location = new Point(520, 10);
            btnQuitar.Click += QuitarItem;
            this.Controls.Add(btnQuitar);

            // ===== TOTALES =====
            lblSubtotal = new Label() { Location = new Point(900, 370), AutoSize = true };
            lblITBIS = new Label() { Location = new Point(900, 400), AutoSize = true };
            lblPropina = new Label() { Location = new Point(900, 430), AutoSize = true };
            lblTotal = new Label() { Location = new Point(900, 470), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

            this.Controls.Add(lblSubtotal);
            this.Controls.Add(lblITBIS);
            this.Controls.Add(lblPropina);
            this.Controls.Add(lblTotal);

            // ===== BOTONES INFERIORES =====
            Button btnPreCuenta = new Button();
            btnPreCuenta.Text = "Pre-Cuenta";
            btnPreCuenta.Size = new Size(150, 40);
            btnPreCuenta.Location = new Point(350, 550);
            btnPreCuenta.Click += (s, e) => MessageBox.Show("Pre-cuenta generada");
            this.Controls.Add(btnPreCuenta);

            Button btnCocina = new Button();
            btnCocina.Text = "Enviar Cocina";
            btnCocina.Size = new Size(150, 40);
            btnCocina.Location = new Point(520, 550);
            btnCocina.Click += (s, e) => MessageBox.Show("Enviado a cocina");
            this.Controls.Add(btnCocina);

            Button btnFacturar = new Button();
            btnFacturar.Text = "Facturar";
            btnFacturar.Size = new Size(150, 40);
            btnFacturar.Location = new Point(690, 550);
            btnFacturar.Click += (s, e) => MessageBox.Show("Factura generada");
            this.Controls.Add(btnFacturar);

            ActualizarTotales();
        }

        // ===== FUNCIONES =====

        private void AgregarProducto(object sender, EventArgs e)
        {
            tabla.Rows.Add(tabla.Rows.Count + 1, "Producto Demo", 100, 1, 100);
            ActualizarTotales();
        }

        private void QuitarItem(object sender, EventArgs e)
        {
            if (tabla.Rows.Count > 0)
                tabla.Rows.RemoveAt(tabla.Rows.Count - 1);

            ActualizarTotales();
        }

        private void BuscarProducto(object sender, EventArgs e)
        {
            string codigo = txtBuscar.Text;

            if (codigo == "1")
                tabla.Rows.Add(1, "Mofongo", 450, 1, 450);
            else if (codigo == "2")
                tabla.Rows.Add(2, "Coca Cola", 60, 1, 60);
            else
                MessageBox.Show("Producto no encontrado");

            ActualizarTotales();
        }

        private void ActualizarTotales()
        {
            double subtotal = 0;

            foreach (DataGridViewRow row in tabla.Rows)
            {
                if (row.Cells[4].Value != null)
                    subtotal += Convert.ToDouble(row.Cells[4].Value);
            }

            double itbis = subtotal * 0.18;
            double propina = subtotal * 0.10;
            double total = subtotal + itbis + propina;

            lblSubtotal.Text = "Subtotal: RD$ " + subtotal.ToString("N2");
            lblITBIS.Text = "ITBIS (18%): RD$ " + itbis.ToString("N2");
            lblPropina.Text = "Propina (10%): RD$ " + propina.ToString("N2");
            lblTotal.Text = "Total: RD$ " + total.ToString("N2");
        }
    }
}