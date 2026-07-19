namespace apiweb.Dtos
{
    public class ClienteCantidadPedidosDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int CantidadPedidos { get; set; }
        public decimal TotalGastado { get; set; }
        public DateTime? FechaUltimoPedido { get; set; }
    }
}
