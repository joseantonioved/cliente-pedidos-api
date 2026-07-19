using apiweb.Models;
using apiweb.Dtos;
using apiweb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

namespace apiweb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidoController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("pedido-y-cliente")]
        public IActionResult Pedidos()
        {
            var pedidos = _context.Pedidos
                .Include(p => p.Cliente)
                .Select(p => new PedidoConClienteDto
                {
                    Id = p.Id,
                    Cliente = p.Cliente.Nombre,
                    FechaPedido = p.FechaPedido,
                    Total = p.Total
                })
                .ToList();

            if (pedidos.Count() == 0)
            {
                return NotFound("No existen pedidos");
            }

            return Ok(pedidos);
        }


        [HttpGet("clientes-y-pedidos")]
        public IActionResult ClientesPedidos()
        {
            var ClientesPedidos = _context.Clientes
                .Include(c => c.Pedidos)
                .Select(c => new ClienteConPedidosDto
                {
                    Nombre = c.Nombre,
                    Pedidos = c.Pedidos.Select(p => new PedidoDto
                    {
                        Id = p.Id,
                        FechaPedido = p.FechaPedido,
                        Total = p.Total
                    }).ToList()
                })
                .ToList();

            if (ClientesPedidos.Count() == 0)
            {
                return NotFound("No hay ningun cliente con pedidos");
            }

            return Ok(ClientesPedidos);
        }


        [HttpGet("pedidos-clientes-productos")]
        public IActionResult PedidosConProductos()
        {
            var pedidos = _context.Pedidos
                .Include(p => p.DetallesPedidos)
                .ThenInclude(dp => dp.Producto)
                .Select(p => new PedidoClienteProductosDto
                {
                    Id = p.Id,
                    Cliente = p.Cliente.Nombre,
                    Fecha = p.FechaPedido,
                    Total = p.Total,
                    Productos = p.DetallesPedidos.Select(dp => new ProductoDetalleDto
                    {
                        Nombre = dp.Producto.Nombre,
                        Cantidad = dp.Cantidad,
                        PrecioUnitario = dp.PrecioUnitario,
                        Subtotal = dp.Subtotal
                    }).ToList()
                }).ToList();

            if (pedidos.Count() == 0)
            {
                return NotFound("No existen pedidos con productos");
            }

            return Ok(pedidos);
        }


        [HttpGet("productos-categoria")]
        public IActionResult ProductoConCategoria()
        {
            var productosCategoria = _context.Productos
                .Select(p => new ProductoCategoriaDto
                {
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Categoria = p.Categoria.Nombre
                }).ToList();

            if (productosCategoria.Count() == 0)
            {
                return NotFound("No existen productos con categorías");
            }

            return Ok(productosCategoria);
        }


        [HttpGet("categorias-productos")]
        public IActionResult CategoriasProductos()
        {
            var categoriasProductos = _context.Categorias
                .Select(c => new CategoriaProductos
                {
                    Categoria = c.Nombre,
                    Productos = c.Productos.Select(p => new ProductosDto
                    {
                        Nombre = p.Nombre
                    }).ToList()

                }).ToList();

            return Ok(categoriasProductos);
        }


        [HttpGet("clientes-pedidos-productos")]
        public IActionResult ClientePedidosProductos()
        {
            var ClientePedidosProductos = _context.Clientes
                .Include(c => c.Pedidos)
                .ThenInclude(p => p.DetallesPedidos)
                .ThenInclude(dp => dp.Producto)
                .Select(c => new ClientePedidosProductosDto
                {
                    Cliente = c.Nombre,
                    Pedidos = c.Pedidos.Select(p => new PedidoProductosDto
                    {
                        Id = p.Id,
                        Productos = p.DetallesPedidos.Select(dp => new ProductosDto
                        {
                            Nombre = dp.Producto.Nombre
                        }).ToList()
                    }).ToList()
                }).ToList();

            if (ClientePedidosProductos.Count() == 0)
            {
                return NotFound("No existen clientes con pedidos y productos");
            }

            return Ok(ClientePedidosProductos);
        }


        [HttpGet("productos-no-vendidos")]
        public IActionResult ProductosNoVendidos()
        {
            var productosNoVendidos = _context.Productos
                .Where(p => p.DetallesPedido.Count == 0)
                .Select(p => new ProductosDto
                {
                    Nombre = p.Nombre
                }).ToList();

            if (productosNoVendidos.Count == 0)
            {
                return NotFound("No existen productos no vendidos");
            }

            return Ok(productosNoVendidos);
        }

        [HttpGet("cliente-con-mayor-gasto")]
        public IActionResult ClienteMayorGasto()
        {
            var clienteMayorGasto = _context.Clientes
                .Select(c => new ClienteGastoDto
                {
                    Nombre = c.Nombre,
                    TotalGastado = c.Pedidos.Sum(p => p.Total)
                })
                .OrderByDescending(c => c.TotalGastado)
                .FirstOrDefault();

            if (clienteMayorGasto == null)
            {
                return BadRequest("No se encontró el cliente con el mayor gasto");
            }

            return Ok(clienteMayorGasto);
        }

        [HttpGet("clientes-cantidad-pedidos")]
        public IActionResult ClientesCantidadPedidos()
        {
            var clientesCantidadPedidos = _context.Clientes
                .Select(c => new ClienteCantidadPedidosDto
                {
                    Nombre = c.Nombre,
                    CantidadPedidos = c.Pedidos.Count(),
                    TotalGastado = c.Pedidos.Sum(p => p.Total),
                    FechaUltimoPedido = c.Pedidos.OrderByDescending(p => p.FechaPedido)
                    .Select(p => (DateTime?)p.FechaPedido)
                    .FirstOrDefault()
                }).ToList();

            if (clientesCantidadPedidos.Count() == 0)
            {
                return BadRequest("No existen clientes con pedidoshh");
            }

                return Ok(clientesCantidadPedidos);  
        }
    }
}
