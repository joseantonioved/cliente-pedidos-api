namespace apiweb.Dtos
{
    public class PedidoConClienteDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
    }
}
