namespace WebComplejoDeportivo_MCV.Autenticacion
{
    public static class Roles
    {
       public const string Administrador = "Admin";
        public const string Empleado = "Empleado";
        public const string Cliente = "Cliente";
        public const string Desarrollador = "Desarrollador";


        public const string AdministradorEmpleado = Administrador + "," + Empleado + "," + Desarrollador;


    }
}
