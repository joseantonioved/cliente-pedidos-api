using Microsoft.OpenApi.MicrosoftExtensions;
using System.ComponentModel.DataAnnotations;

namespace apiweb.Dtos
{
    public class ClienteCrearDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        public string Email { get; set; } = string.Empty;

        [StringLength (10, ErrorMessage = "El teléfono debe tener 10 caracteres")]
        public string? Telefono { get; set; }

        public string? Direccion { get; set; }
    }
}