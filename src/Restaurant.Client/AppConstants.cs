namespace Restaurant.Client;

/// <summary>
/// Constantes fiscales y de negocio utilizadas en toda la aplicación.
/// Centralizar aquí evita magic numbers dispersos en el código.
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// ITBIS dominicano (Impuesto sobre Transferencia de Bienes Industrializados y Servicios) — 18%.
    /// </summary>
    public const decimal ITBIS_RATE = 0.18m;

    /// <summary>
    /// Propina estándar aplicada automáticamente — 10%.
    /// </summary>
    public const decimal PROPINA_RATE = 0.10m;

    /// <summary>
    /// Stock mínimo para considerar un producto en alerta de inventario bajo.
    /// </summary>
    public const int LOW_STOCK_THRESHOLD = 5;
}
