using apiweb.Models;
using apiweb.Dtos;
using apiweb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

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

            if ( ClientesPedidos.Count() == 0)
            {
                return NotFound("No hay ningun cliente con pedidos");
            }

            return Ok(ClientesPedidos);
        }


    }
}
