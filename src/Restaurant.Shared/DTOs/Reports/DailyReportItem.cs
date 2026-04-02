namespace Restaurant.Shared.DTOs.Reports;

public record DailyReportItem(
    DateTime Fecha,
    decimal IngresosBrutos,
    decimal ITBIS,
    decimal Propina,
    decimal NetTotal);
