using Microsoft.AspNetCore.Mvc;
using apiweb.Data;
using apiweb.Models;
using apiweb.Dtos;

namespace apiweb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult ObtenerProducto()
        {
            var productos = _context.Productos.Where(pr => pr.Activo && pr.Stock > 0).
                OrderByDescending(p => p.Stock).ToList(); 

            var productosMostrar = productos.Select(p => new ProductoDto 
            { 
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock, 
            }).ToList(); 

            
            
            return Ok(productosMostrar);
        }
    }
}
