namespace apiweb.Dtos
{
    public class PedidoProductosDto
    {
        public int Id { get; set; }
        public List<ProductosDto> Productos { get; set; } = new List<ProductosDto>();
    }
}
