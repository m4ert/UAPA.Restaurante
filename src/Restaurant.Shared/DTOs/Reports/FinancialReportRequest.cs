namespace Restaurant.Shared.DTOs.Reports;

public record FinancialReportRequest(
    DateTime? FechaInicio, 
    DateTime? FechaFin
);
