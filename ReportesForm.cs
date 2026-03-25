using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sistemarestaurante
{
    public class ReportesForm : Form
    {
        DataGridView tabla;

        public ReportesForm()
        {
            this.Text = "Reportes Financieros";
            this.Size = new Size(1100, 650);
            this.BackColor = Color.FromArgb(245, 245, 245);

            CrearUI();
        }

        private void CrearUI()
        {
            Label titulo = new Label();
            titulo.Text = "Reportes Financieros";
            titulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titulo.Location = new Point(20, 20);
            titulo.AutoSize = true;
            this.Controls.Add(titulo);

            Button btnImprimir = new Button();
            btnImprimir.Text = "🖨 Imprimir";
            btnImprimir.Location = new Point(800, 20);
            btnImprimir.Click += (s, e) => MessageBox.Show("Impresión simulada");
            this.Controls.Add(btnImprimir);

            Button btnAyuda = new Button();
            btnAyuda.Text = "? Ayuda";
            btnAyuda.Location = new Point(910, 20);
            btnAyuda.Click += (s, e) => MessageBox.Show("Ayuda del sistema");
            this.Controls.Add(btnAyuda);

            GroupBox filtros = new GroupBox();
            filtros.Text = "Filtros de Reporte";
            filtros.Location = new Point(20, 60);
            filtros.Size = new Size(1040, 80);
            this.Controls.Add(filtros);

            Label lblInicio = new Label();
            lblInicio.Text = "Fecha Inicio:";
            lblInicio.Location = new Point(20, 30);
            filtros.Controls.Add(lblInicio);

            DateTimePicker dtInicio = new DateTimePicker();
            dtInicio.Location = new Point(110, 25);
            dtInicio.Format = DateTimePickerFormat.Custom;
            dtInicio.CustomFormat = "dd/MM/yyyy";
            filtros.Controls.Add(dtInicio);

            Label lblFin = new Label();
            lblFin.Text = "Fecha Fin:";
            lblFin.Location = new Point(350, 30);
            filtros.Controls.Add(lblFin);

            DateTimePicker dtFin = new DateTimePicker();
            dtFin.Location = new Point(430, 25);
            dtFin.Format = DateTimePickerFormat.Custom;
            dtFin.CustomFormat = "dd/MM/yyyy";
            filtros.Controls.Add(dtFin);

            Button btnBuscar = new Button();
            btnBuscar.Text = "Buscar";
            btnBuscar.Location = new Point(700, 23);
            btnBuscar.Click += (s, e) => MessageBox.Show("Filtro aplicado");
            filtros.Controls.Add(btnBuscar);

            tabla = new DataGridView();
            tabla.Location = new Point(20, 150);
            tabla.Size = new Size(1040, 350);

            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            tabla.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tabla.RowTemplate.Height = 30;

            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            tabla.Columns.Add("Fecha", "Fecha");
            tabla.Columns.Add("Ingresos", "Ingresos Brutos");
            tabla.Columns.Add("ITBIS", "ITBIS (18%)");
            tabla.Columns.Add("Propina", "Propina (10%)");
            tabla.Columns.Add("Total", "Total Neto");

            tabla.Rows.Add("01/10/2023", "RD$ 15,450", "RD$ 2,781", "RD$ 1,545", "RD$ 11,124");
            tabla.Rows.Add("02/10/2023", "RD$ 12,300", "RD$ 2,214", "RD$ 1,230", "RD$ 8,856");

            this.Controls.Add(tabla);

            Label total = new Label();
            total.Text = "TOTAL: RD$ 77,472.00";
            total.ForeColor = Color.Blue;
            total.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            total.Location = new Point(800, 510);
            this.Controls.Add(total);

            Button btnPDF = new Button();
            btnPDF.Text = "Generar Reporte PDF";
            btnPDF.Location = new Point(800, 540);
            btnPDF.Click += (s, e) => MessageBox.Show("PDF generado");
            this.Controls.Add(btnPDF);
        }
    }
}