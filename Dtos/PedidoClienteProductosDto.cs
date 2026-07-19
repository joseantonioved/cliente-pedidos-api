namespace apiweb.Dtos
{
    public class PedidoClienteProductosDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public List<ProductoDetalleDto> Productos { get; set; } = new();

    }
}
