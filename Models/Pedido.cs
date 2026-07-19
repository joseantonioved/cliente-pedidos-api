namespace apiweb.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal Total { get; set; }

        public Cliente Cliente {  get; set; }
        public ICollection<DetallePedido> DetallesPedidos { get; set; } = new List<DetallePedido>();
    }
}
