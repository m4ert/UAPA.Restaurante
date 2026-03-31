namespace Restaurante.Shared.DTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }

        // 🔴 SOLUCIÓN AL ERROR CS8618
        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        // Opcional (depende de tu API)
        public string Descripcion { get; set; } = string.Empty;

        public int Stock { get; set; }
    }
}