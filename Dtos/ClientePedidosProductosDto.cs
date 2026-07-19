namespace apiweb.Dtos
{
    public class ClientePedidosProductosDto
    {
        public string Cliente { get; set; } = string.Empty;
        public List<PedidoProductosDto> Pedidos { get; set; } = new List<PedidoProductosDto>();
    }
    
}
