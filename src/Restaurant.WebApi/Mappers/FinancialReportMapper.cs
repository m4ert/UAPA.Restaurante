using Restaurant.Shared.DTOs.Reports;

namespace Restaurant.WebApi.Mappers;

public static class FinancialReportMapper
{
    public static DailyReportItem ToDailyItem(DateTime date, double totalAmount)
    {
        var gross = (decimal)totalAmount;
        
        // ITBIS: 18% sobre el subtotal.
        // Propina Legal: 10% sobre el subtotal.
        // Total = Subtotal * 1.28
        var subtotal = gross / 1.28m;
        var itbis = subtotal * 0.18m;
        var propina = subtotal * 0.10m;
        
        // Total Neto: Ingresos Brutos - ITBIS - Propina
        var neto = gross - itbis - propina;

        return new DailyReportItem(date, gross, itbis, propina, neto);
    }
}
