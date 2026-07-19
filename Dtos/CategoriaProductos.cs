namespace apiweb.Dtos
{
    public class CategoriaProductos
    {
        public string Categoria { get; set; } = string.Empty;
        public List<ProductosDto> Productos { get; set; } = new List<ProductosDto>();
    }
}
