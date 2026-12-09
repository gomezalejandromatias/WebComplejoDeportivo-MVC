namespace WebComplejoDeportivo_MCV.Models.ViewModels
{
    public class ModificarUsuarioViewModel
    {

        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }

        public int RolId { get; set; }
        public int? ComplejoId { get; set; }

        public string ? NombreRol { get; set; }
        public string? NombreComplejo { get; set; }




    }
}
