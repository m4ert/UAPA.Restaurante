using System;
using System.Drawing;
using System.Windows.Forms;
using Restaurant.Client.Services;
using Restaurant.Shared.Enums;

namespace Restaurant.Client.Features.Admin;

public class ReportesForm : Form
{
    private readonly IApiService _apiService;
    private readonly SessionContext _session;

    private DataGridView tabla;
    private DateTimePicker dtInicio;
    private DateTimePicker dtFin;
    private Label lblTotal;
    private Button btnBuscar;

    public ReportesForm(IApiService apiService, SessionContext session)
    {
        _apiService = apiService;
        _session    = session;

        // Validación de rol: solo Administrator puede ver reportes financieros
        if (!_session.HasRole(UserRole.Administrator))
        {
            this.Load += (s, e) =>
            {
                MessageBox.Show(
                    "Acceso denegado.\nSolo los administradores pueden ver los reportes financieros.",
                    "Sin permisos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.Close();
            };
            return;
        }

        this.Text      = "Reportes Financieros";
        this.Size      = new Size(1100, 650);
        this.BackColor = Color.FromArgb(245, 245, 245);

        CrearUI();
    }

    // ── Construcción de UI ───────────────────────────────────────────────────

    private void CrearUI()
    {
        Label titulo = new Label();
        titulo.Text     = "Reportes Financieros";
        titulo.Font     = new Font("Segoe UI", 14, FontStyle.Bold);
        titulo.Location = new Point(20, 20);
        titulo.AutoSize = true;
        this.Controls.Add(titulo);

        Button btnImprimir = new Button();
        btnImprimir.Text     = "🖨 Imprimir";
        btnImprimir.Location = new Point(800, 20);
        btnImprimir.Click   += (s, e) => MessageBox.Show("Impresión simulada");
        this.Controls.Add(btnImprimir);

        Button btnAyuda = new Button();
        btnAyuda.Text     = "? Ayuda";
        btnAyuda.Location = new Point(910, 20);
        btnAyuda.Click   += (s, e) => MessageBox.Show("Ayuda del sistema");
        this.Controls.Add(btnAyuda);

        // ── Filtros ──────────────────────────────────────────────────────────
        GroupBox filtros = new GroupBox();
        filtros.Text     = "Filtros de Reporte";
        filtros.Location = new Point(20, 60);
        filtros.Size     = new Size(1040, 80);
        this.Controls.Add(filtros);

        Label lblInicio = new Label();
        lblInicio.Text     = "Fecha Inicio:";
        lblInicio.Location = new Point(20, 30);
        filtros.Controls.Add(lblInicio);

        dtInicio = new DateTimePicker();
        dtInicio.Location     = new Point(110, 25);
        dtInicio.Format       = DateTimePickerFormat.Custom;
        dtInicio.CustomFormat = "dd/MM/yyyy";
        dtInicio.Value        = DateTime.Today.AddDays(-30); // último mes por defecto
        filtros.Controls.Add(dtInicio);

        Label lblFin = new Label();
        lblFin.Text     = "Fecha Fin:";
        lblFin.Location = new Point(350, 30);
        filtros.Controls.Add(lblFin);

        dtFin = new DateTimePicker();
        dtFin.Location     = new Point(430, 25);
        dtFin.Format       = DateTimePickerFormat.Custom;
        dtFin.CustomFormat = "dd/MM/yyyy";
        dtFin.Value        = DateTime.Today;
        filtros.Controls.Add(dtFin);

        btnBuscar = new Button();
        btnBuscar.Text     = "Buscar";
        btnBuscar.Location = new Point(700, 23);
        btnBuscar.Click   += BtnBuscar_Click;
        filtros.Controls.Add(btnBuscar);

        // ── Tabla ────────────────────────────────────────────────────────────
        tabla = new DataGridView();
        tabla.Location    = new Point(20, 150);
        tabla.Size        = new Size(1040, 350);
        tabla.AutoSizeColumnsMode  = DataGridViewAutoSizeColumnsMode.Fill;
        tabla.AutoSizeRowsMode     = DataGridViewAutoSizeRowsMode.AllCells;
        tabla.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        tabla.RowTemplate.Height  = 30;
        tabla.ReadOnly            = true;
        tabla.AllowUserToAddRows  = false;

        tabla.EnableHeadersVisualStyles = false;
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);
        tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

        tabla.Columns.Add("Fecha",    "Fecha");
        tabla.Columns.Add("Ingresos", "Ingresos Brutos");
        tabla.Columns.Add("ITBIS",    $"ITBIS ({AppConstants.ITBIS_RATE:P0})");
        tabla.Columns.Add("Propina",  $"Propina ({AppConstants.PROPINA_RATE:P0})");
        tabla.Columns.Add("Total",    "Total Neto");

        this.Controls.Add(tabla);

        // ── Total General ────────────────────────────────────────────────────
        lblTotal = new Label();
        lblTotal.Text      = "TOTAL: —";
        lblTotal.ForeColor = Color.FromArgb(0, 102, 204);
        lblTotal.Font      = new Font("Segoe UI", 12, FontStyle.Bold);
        lblTotal.Location  = new Point(700, 510);
        lblTotal.AutoSize  = true;
        this.Controls.Add(lblTotal);

        Button btnPDF = new Button();
        btnPDF.Text     = "Generar Reporte PDF";
        btnPDF.Location = new Point(800, 540);
        btnPDF.Click   += (s, e) => MessageBox.Show("PDF generado");
        this.Controls.Add(btnPDF);

        // Cargar automáticamente el rango por defecto
        CargarReporte();
    }

    // ── Carga del Reporte ────────────────────────────────────────────────────

    private async void BtnBuscar_Click(object sender, EventArgs e)
    {
        if (dtInicio.Value > dtFin.Value)
        {
            MessageBox.Show("La fecha de inicio no puede ser posterior a la fecha fin.");
            return;
        }
        await CargarReporte();
    }

    private async Task CargarReporte()
    {
        btnBuscar.Enabled = false;
        tabla.Rows.Clear();
        lblTotal.Text = "TOTAL: Cargando...";

        try
        {
            var reporte = await _apiService.GetFinancialReportAsync(dtInicio.Value, dtFin.Value);

            decimal totalNeto = 0;

            foreach (var item in reporte.Items)
            {
                tabla.Rows.Add(
                    item.Fecha.ToString("dd/MM/yyyy"),
                    $"RD$ {item.IngresosBrutos:N2}",
                    $"RD$ {item.ITBIS:N2}",
                    $"RD$ {item.Propina:N2}",
                    $"RD$ {item.NetTotal:N2}"
                );
                totalNeto += item.NetTotal;
            }

            lblTotal.Text = reporte.Items.Count > 0
                ? $"TOTAL NETO: RD$ {totalNeto:N2}"
                : "TOTAL: RD$ 0.00 — Sin datos en el período";
        }
        catch (Exception ex)
        {
            lblTotal.Text = "TOTAL: Error";
            MessageBox.Show("Error al obtener el reporte: " + ex.Message);
        }
        finally
        {
            btnBuscar.Enabled = true;
        }
    }
}
