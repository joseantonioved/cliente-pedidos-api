namespace apiweb.Dtos
{
    public class ClienteConPedidosDto
    {
        public string Nombre { get; set; }

        public List<PedidoDto> Pedidos { get; set; } = new List<PedidoDto>();

    }
}
