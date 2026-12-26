using System.ComponentModel.DataAnnotations;

namespace WebComplejoDeportivo_MCV.Models.ViewModels
{
    public class PerfilComplejoViewModel
    {

        public int ComplejoId { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del complejo")]
        public string NombreComercial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la dirección del predio")]
        public string Direccion { get; set; } = string.Empty;

        public string Ubicacion {get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public string? LogoUrl { get; set; }

        public IFormFile? LogoArchivo { get; set; }



    }
}
