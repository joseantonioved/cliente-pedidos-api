using apiweb.Data;
using apiweb.Models;
using apiweb.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace apiweb.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ClienteController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult ObtenerClientes()
        {
            var clientes = _context.Clientes.Select(c => new ClienteDto
            {
                Nombre = c.Nombre,
                Email = c.Email,
                Telefono = c.Telefono,
                Direccion = c.Direccion
            }).ToList();

            return Ok(clientes);
        }


        [HttpGet("{id}")]
        public IActionResult ObtenerClientePorId(int id)
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
            {
                return NotFound("Cliente no encontrado");
            }

            ClienteDto mostrarCliente = new ClienteDto()
            {
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };
            return Ok(mostrarCliente);
        }


        [HttpPost]
        public IActionResult CrearCliente(ClienteCrearDto cliente)
        {
            var clienteEncontrado = _context.Clientes.FirstOrDefault(c => c.Email == cliente.Email);

            if (clienteEncontrado != null)
            {
                return BadRequest("Este correo ya esta en uso");
            }

            Cliente nuevoCliente = new Cliente()
            {
                Nombre = cliente.Nombre,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                FechaRegistro = DateTime.Now,
                Activo = true
            };
                

            _context.Clientes.Add(nuevoCliente);
            _context.SaveChanges();
            return Ok("Cliente creado");
        }


        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, ClienteDto cliente)
        {
            var clienteEncontrado = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (clienteEncontrado == null)
            {
                return NotFound();
            }

            clienteEncontrado.Nombre = cliente.Nombre;
            clienteEncontrado.Telefono = cliente.Telefono;
            clienteEncontrado.Direccion = cliente.Direccion;

            _context.SaveChanges();
            return Ok("Cliente actualizado");
        }


        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var clienteEncontrado = _context.Clientes.FirstOrDefault(c => c.Id == id);
            if (clienteEncontrado == null)
            {
                return NotFound("Cliente no encontrado");
            }

            clienteEncontrado.Activo = false;

            _context.SaveChanges();
            return Ok("Cliente eliminado correctamente");
        }

    }
}
