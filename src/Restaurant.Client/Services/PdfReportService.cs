using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Restaurant.Client.Services;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.DTOs.Products;
using Restaurant.Shared.DTOs.Reports;
using Color = QuestPDF.Infrastructure.Color;

namespace Restaurant.Client.Services;

/// <summary>
/// Servicio centralizado de generación de PDFs usando QuestPDF.
/// Todos los métodos guardan el PDF en una ruta temporal y retornan la ruta
/// para que el llamador la abra con Process.Start.
/// </summary>
public class PdfReportService
{
    static PdfReportService()
    {
        // Licencia comunitaria (proyectos sin fines comerciales o < $1M anual)
        Settings.License = LicenseType.Community;
    }

    // ── Ticket de Ventas (80mm) ──────────────────────────────────────────────

    /// <summary>
    /// Genera un ticket de 80mm (pre-cuenta o factura final) y retorna la ruta del PDF.
    /// </summary>
    public string GenerarTicketVentas(PreCuentaResponseDto data, bool esFactura)
    {
        string rutaPdf = Path.Combine(Path.GetTempPath(),
            $"ticket_{data.OrderId}_{(esFactura ? "factura" : "precuenta")}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

        // 80 mm wide ticket
        const float ticketWidthMm = 80;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(ticketWidthMm, PageSizes.A4.Height, Unit.Millimetre);
                page.Margin(4, Unit.Millimetre);
                page.DefaultTextStyle(x => x.FontFamily("Courier New").FontSize(9));

                page.Content().Column(col =>
                {
                    // ── Encabezado ──────────────────────────────────────────
                    col.Item().AlignCenter().Text("RESTAURANTE UAPA")
                        .Bold().FontSize(12);

                    col.Item().AlignCenter().Text(esFactura ? "** FACTURA **" : "-- PRE-CUENTA --")
                        .Bold().FontSize(10);

                    col.Item().PaddingVertical(2).LineHorizontal(0.5f);

                    col.Item().Text($"Mesa   : {data.TableName}");
                    col.Item().Text($"Mesero : {data.WaiterName}");
                    col.Item().Text($"Fecha  : {data.Stamp:dd/MM/yyyy HH:mm}");
                    col.Item().Text($"Orden  : #{data.OrderId}");

                    col.Item().PaddingVertical(2).LineHorizontal(0.5f);

                    // ── Detalle de productos ─────────────────────────────────
                    col.Item().Text("DESCRIPCIÓN        CANT  PRECIO  TOTAL")
                        .Bold().FontSize(8);
                    col.Item().LineHorizontal(0.5f);

                    foreach (var item in data.Details)
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem(4).Text(TruncPad(item.ProductName, 14)).FontSize(8);
                            row.RelativeItem(1).AlignCenter().Text(item.Quantity.ToString()).FontSize(8);
                            row.RelativeItem(2).AlignRight().Text($"{item.Price:N2}").FontSize(8);
                            row.RelativeItem(2).AlignRight().Text($"{item.SubTotal:N2}").FontSize(8);
                        });
                    }

                    col.Item().PaddingVertical(2).LineHorizontal(0.5f);

                    // ── Totales ──────────────────────────────────────────────
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("SubTotal:");
                        row.RelativeItem().AlignRight().Text($"RD$ {data.SubTotal:N2}");
                    });
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"ITBIS (18%):");
                        row.RelativeItem().AlignRight().Text($"RD$ {data.Itbis:N2}");
                    });
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Propina (10%):");
                        row.RelativeItem().AlignRight().Text($"RD$ {data.Propina:N2}");
                    });

                    col.Item().PaddingTop(2).LineHorizontal(1f);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text("TOTAL:").Bold().FontSize(11);
                        row.RelativeItem().AlignRight()
                            .Text($"RD$ {data.Total:N2}").Bold().FontSize(11);
                    });

                    col.Item().PaddingVertical(3).LineHorizontal(0.5f);

                    // ── Pie de página ────────────────────────────────────────
                    if (esFactura)
                    {
                        col.Item().AlignCenter().Text("*** GRACIAS POR SU VISITA ***")
                            .Bold().FontSize(9);
                        col.Item().AlignCenter().Text("Pago procesado — FACTURADO")
                            .FontSize(8);
                    }
                    else
                    {
                        col.Item().AlignCenter().Text("** Esta es una pre-cuenta **").Italic().FontSize(8);
                        col.Item().AlignCenter().Text("El total puede cambiar al facturar.").Italic().FontSize(8);
                    }

                    col.Item().PaddingTop(2).AlignCenter()
                        .Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}").FontSize(7);
                });
            });
        }).GeneratePdf(rutaPdf);

        return rutaPdf;
    }

    // ── Reporte de Inventario (A4) ───────────────────────────────────────────

    /// <summary>
    /// Genera un reporte A4 con el inventario actual.
    /// </summary>
    public string GenerarReporteInventario(
        IList<ProductResponseDto> productos,
        string? filtroCategoria = null)
    {
        string rutaPdf = Path.Combine(Path.GetTempPath(),
            $"inventario_{DateTime.Now:yyyyMMddHHmmss}.pdf");

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                // ── Encabezado de página ─────────────────────────────────────
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("RESTAURANTE UAPA").Bold().FontSize(16);
                            c.Item().Text("Reporte de Inventario de Existencias").FontSize(11);
                        });
                        row.ConstantItem(200).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Fecha: {DateTime.Now:dd/MM/yyyy}").FontSize(9);
                            c.Item().Text($"Hora : {DateTime.Now:HH:mm}").FontSize(9);
                            if (!string.IsNullOrEmpty(filtroCategoria))
                                c.Item().Text($"Categoría: {filtroCategoria}").Bold().FontSize(9);
                            else
                                c.Item().Text("Todas las categorías").FontSize(9);
                        });
                    });
                    col.Item().PaddingTop(4).LineHorizontal(1.5f).LineColor("#0066CC");
                });

                // ── Contenido ────────────────────────────────────────────────
                page.Content().PaddingTop(10).Column(col =>
                {
                    // Resumen rápido
                    int totalProductos  = productos.Count;
                    int bajoStock       = productos.Count(p => p.Stock <= AppConstants.LOW_STOCK_THRESHOLD);
                    decimal valorTotal  = productos.Sum(p => p.Price * p.Stock);

                    col.Item().Background("#F0F4FF").Padding(8).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Total Productos").FontSize(9).FontColor("#555555");
                            c.Item().Text(totalProductos.ToString()).Bold().FontSize(14);
                        });
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Bajo Stock").FontSize(9).FontColor("#555555");
                            c.Item().Text(bajoStock.ToString()).Bold().FontSize(14)
                                .FontColor(bajoStock > 0 ? "#CC0000" : "#009900");
                        });
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Valor en Inventario").FontSize(9).FontColor("#555555");
                            c.Item().Text($"RD$ {valorTotal:N2}").Bold().FontSize(14);
                        });
                    });

                    col.Item().PaddingTop(12);

                    // Tabla de productos
                    col.Item().Table(table =>
                    {
                        // Definir columnas
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(30);   // #
                            cols.ConstantColumn(70);   // Código
                            cols.RelativeColumn(3);    // Nombre
                            cols.RelativeColumn(2);    // Categoría
                            cols.ConstantColumn(50);   // Stock
                            cols.ConstantColumn(80);   // Precio
                            cols.ConstantColumn(90);   // Valor Total
                        });

                        // Encabezados de tabla
                        static IContainer HeaderCell(IContainer container) =>
                            container.Background("#0066CC").Padding(5);

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("#")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).Text("Código")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).Text("Nombre")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).Text("Categoría")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).AlignCenter().Text("Stock")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).AlignRight().Text("Precio Unit.")
                                .Bold().FontSize(9).FontColor(Colors.White);
                            header.Cell().Element(HeaderCell).AlignRight().Text("Valor Total")
                                .Bold().FontSize(9).FontColor(Colors.White);
                        });

                        // Filas de productos
                        int i = 1;
                        foreach (var p in productos)
                        {
                            bool bajoStockItem = p.Stock <= AppConstants.LOW_STOCK_THRESHOLD;
                            string bgColor = i % 2 == 0 ? Color.FromHex("#F9F9F9") : Colors.White;

                            static IContainer DataCell(IContainer c, string bg) =>
                                c.Background(bg).BorderBottom(0.5f).BorderColor("#DDDDDD").Padding(4);

                            table.Cell().Element(c => DataCell(c, bgColor))
                                .Text(i.ToString()).FontSize(9).FontColor("#888888");
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .Text(p.Code).FontSize(9);
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .Text(p.Name).FontSize(9);
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .Text(p.CategoryName).FontSize(9);
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .AlignCenter().Text(p.Stock.ToString())
                                .FontSize(9)
                                .FontColor(bajoStockItem ? "#CC0000" : Colors.Black);
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .AlignRight().Text($"RD$ {p.Price:N2}").FontSize(9);
                            table.Cell().Element(c => DataCell(c, bgColor))
                                .AlignRight().Text($"RD$ {p.Price * p.Stock:N2}").FontSize(9);

                            i++;
                        }
                    });

                    // Leyenda de stock bajo
                    if (bajoStock > 0)
                    {
                        col.Item().PaddingTop(8)
                            .Text($"* {bajoStock} producto(s) en rojo tienen stock ≤ {AppConstants.LOW_STOCK_THRESHOLD} unidades.")
                            .FontSize(8).FontColor("#CC0000").Italic();
                    }
                });

                // ── Pie de página ────────────────────────────────────────────
                page.Footer().AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ").FontSize(8).FontColor("#888888");
                        x.CurrentPageNumber().FontSize(8).FontColor("#888888");
                        x.Span(" de ").FontSize(8).FontColor("#888888");
                        x.TotalPages().FontSize(8).FontColor("#888888");
                        x.Span($"   —   Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8).FontColor("#888888");
                    });
            });
        }).GeneratePdf(rutaPdf);

        return rutaPdf;
    }

    // ── Reporte Financiero / Cierre de Caja (A4) ────────────────────────────

    /// <summary>
    /// Genera un reporte financiero A4 con resumen de ventas por rango de fechas.
    /// </summary>
    public string GenerarReporteFinanciero(
        FinancialReportResponse reporte,
        DateTime desde,
        DateTime hasta,
        string generadoPor = "Sistema")
    {
        string rutaPdf = Path.Combine(Path.GetTempPath(),
            $"reporte_financiero_{desde:yyyyMMdd}_{hasta:yyyyMMdd}_{DateTime.Now:HHmmss}.pdf");

        decimal totalBruto   = reporte.Items.Sum(i => i.IngresosBrutos);
        decimal totalITBIS   = reporte.Items.Sum(i => i.ITBIS);
        decimal totalPropina = reporte.Items.Sum(i => i.Propina);
        decimal totalNeto    = reporte.Items.Sum(i => i.NetTotal);

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                // ── Encabezado ────────────────────────────────────────────────
                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("RESTAURANTE UAPA").Bold().FontSize(18);
                            c.Item().Text("Cierre de Caja / Resumen de Ventas").FontSize(12);
                            c.Item().PaddingTop(4)
                                .Text($"Período: {desde:dd/MM/yyyy} — {hasta:dd/MM/yyyy}")
                                .Bold().FontSize(11);
                        });
                        row.ConstantItem(180).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9);
                            c.Item().Text($"Por: {generadoPor}").FontSize(9);
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(2f).LineColor("#0066CC");
                });

                // ── Contenido ─────────────────────────────────────────────────
                page.Content().PaddingTop(12).Column(col =>
                {
                    // Tarjetas de resumen
                    col.Item().Row(row =>
                    {
                        TarjetaResumen(row.RelativeItem(), "Ingresos Brutos",
                            $"RD$ {totalBruto:N2}", "#0066CC");
                        row.ConstantItem(10);
                        TarjetaResumen(row.RelativeItem(), $"ITBIS ({AppConstants.ITBIS_RATE:P0})",
                            $"RD$ {totalITBIS:N2}", "#FF8C00");
                        row.ConstantItem(10);
                        TarjetaResumen(row.RelativeItem(), $"Propina ({AppConstants.PROPINA_RATE:P0})",
                            $"RD$ {totalPropina:N2}", "#228B22");
                        row.ConstantItem(10);
                        TarjetaResumen(row.RelativeItem(), "Total Neto",
                            $"RD$ {totalNeto:N2}", "#8B0000");
                    });

                    col.Item().PaddingTop(16);

                    if (reporte.Items.Count == 0)
                    {
                        col.Item().AlignCenter().PaddingTop(30)
                            .Text("No hay datos de ventas en el período seleccionado.")
                            .FontSize(13).Italic().FontColor("#888888");
                    }
                    else
                    {
                        // Tabla detallada por día
                        col.Item().Text("Detalle Diario")
                            .Bold().FontSize(12).FontColor("#0066CC");
                        col.Item().PaddingBottom(6).LineHorizontal(0.5f).LineColor("#0066CC");

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(90);   // Fecha
                                cols.RelativeColumn();     // Ingresos Brutos
                                cols.RelativeColumn();     // ITBIS
                                cols.RelativeColumn();     // Propina
                                cols.RelativeColumn();     // Total Neto
                            });

                            static IContainer Hdr(IContainer c) =>
                                c.Background("#0066CC").Padding(6);

                            table.Header(h =>
                            {
                                h.Cell().Element(Hdr).Text("Fecha")
                                    .Bold().FontSize(9).FontColor(Colors.White);
                                h.Cell().Element(Hdr).AlignRight().Text("Ing. Brutos")
                                    .Bold().FontSize(9).FontColor(Colors.White);
                                h.Cell().Element(Hdr).AlignRight().Text("ITBIS")
                                    .Bold().FontSize(9).FontColor(Colors.White);
                                h.Cell().Element(Hdr).AlignRight().Text("Propina")
                                    .Bold().FontSize(9).FontColor(Colors.White);
                                h.Cell().Element(Hdr).AlignRight().Text("Total Neto")
                                    .Bold().FontSize(9).FontColor(Colors.White);
                            });

                            int i = 1;
                            foreach (var item in reporte.Items.OrderBy(x => x.Fecha))
                            {
                                string bg = i % 2 == 0 ? "#F5F5F5" : Colors.White;

                                static IContainer Row(IContainer c, string bg) =>
                                    c.Background(bg).BorderBottom(0.5f)
                                     .BorderColor("#E0E0E0").Padding(5);

                                table.Cell().Element(c => Row(c, bg))
                                    .Text(item.Fecha.ToString("dd/MM/yyyy")).FontSize(9);
                                table.Cell().Element(c => Row(c, bg))
                                    .AlignRight().Text($"RD$ {item.IngresosBrutos:N2}").FontSize(9);
                                table.Cell().Element(c => Row(c, bg))
                                    .AlignRight().Text($"RD$ {item.ITBIS:N2}").FontSize(9);
                                table.Cell().Element(c => Row(c, bg))
                                    .AlignRight().Text($"RD$ {item.Propina:N2}").FontSize(9);
                                table.Cell().Element(c => Row(c, bg))
                                    .AlignRight().Text($"RD$ {item.NetTotal:N2}").FontSize(9).Bold();
                                i++;
                            }

                            // Fila de totales
                            static IContainer TotalRow(IContainer c) =>
                                c.Background("#E8F0FF").BorderTop(1.5f)
                                 .BorderColor("#0066CC").Padding(6);

                            table.Cell().Element(TotalRow).Text("TOTALES").Bold().FontSize(9);
                            table.Cell().Element(TotalRow).AlignRight()
                                .Text($"RD$ {totalBruto:N2}").Bold().FontSize(9);
                            table.Cell().Element(TotalRow).AlignRight()
                                .Text($"RD$ {totalITBIS:N2}").Bold().FontSize(9);
                            table.Cell().Element(TotalRow).AlignRight()
                                .Text($"RD$ {totalPropina:N2}").Bold().FontSize(9);
                            table.Cell().Element(TotalRow).AlignRight()
                                .Text($"RD$ {totalNeto:N2}").Bold().FontSize(9)
                                .FontColor("#8B0000");
                        });

                        // Observaciones / análisis
                        col.Item().PaddingTop(16);
                        col.Item().Text("Observaciones").Bold().FontSize(11).FontColor("#0066CC");
                        col.Item().PaddingBottom(4).LineHorizontal(0.5f).LineColor("#0066CC");

                        int diasConVentas = reporte.Items.Count(x => x.IngresosBrutos > 0);
                        decimal promDiario = diasConVentas > 0 ? totalNeto / diasConVentas : 0;
                        var mejorDia = reporte.Items.MaxBy(x => x.NetTotal);

                        col.Item().PaddingLeft(10).Column(obs =>
                        {
                            obs.Item().Text($"• Días con ventas: {diasConVentas} de {reporte.Items.Count}")
                                .FontSize(10);
                            obs.Item().Text($"• Promedio diario (neto): RD$ {promDiario:N2}")
                                .FontSize(10);
                            if (mejorDia != null)
                                obs.Item().Text($"• Mejor día: {mejorDia.Fecha:dd/MM/yyyy} — RD$ {mejorDia.NetTotal:N2}")
                                    .FontSize(10).Bold();
                        });
                    }
                });

                // ── Pie de página ─────────────────────────────────────────────
                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text("Documento generado automáticamente — Uso interno")
                        .FontSize(8).FontColor("#AAAAAA").Italic();
                    row.ConstantItem(120).AlignRight().Text(x =>
                    {
                        x.Span("Pág. ").FontSize(8).FontColor("#888888");
                        x.CurrentPageNumber().FontSize(8);
                        x.Span(" / ").FontSize(8).FontColor("#888888");
                        x.TotalPages().FontSize(8);
                    });
                });
            });
        }).GeneratePdf(rutaPdf);

        return rutaPdf;
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    /// <summary>Abre un PDF con el visor predeterminado del sistema.</summary>
    public static void AbrirPdf(string rutaPdf)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = rutaPdf,
            UseShellExecute = true
        });
    }

    private static void TarjetaResumen(IContainer container, string titulo, string valor, string color)
    {
        container
            .Border(1f).BorderColor(color)
            .Background("#FAFAFA")
            .Padding(10)
            .Column(col =>
            {
                col.Item().Text(titulo).FontSize(9).FontColor("#555555");
                col.Item().PaddingTop(4).Text(valor).Bold().FontSize(13).FontColor(color);
            });
    }

    private static string TruncPad(string text, int length)
        => text.Length > length ? text[..length] : text.PadRight(length);
}
