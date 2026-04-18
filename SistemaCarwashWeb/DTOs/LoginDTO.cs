namespace SistemaCarwashWeb.DTOs
{
    public class LoginRequestDTO
    {
        public string NombreUser { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
    }
}