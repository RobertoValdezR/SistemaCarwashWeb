namespace SistemaCarwashWeb.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string NombreUser { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}
