using Dapper;
using SistemaCarwashWeb.DTOs;
using SistemaCarwashWeb.Helpers;
using SistemaCarwashWeb.Models;

namespace SistemaCarwashWeb.Services
{
    public class AuthService
    {
        private readonly ConexionDB _conexion;
        private readonly AuthHelper _authHelper;

        public AuthService(ConexionDB conexion, AuthHelper authHelper)
        {
            _conexion = conexion;
            _authHelper = authHelper;
        }

        public async Task<LoginResponseDTO?> Login(LoginRequestDTO request)
        {
            using var con = _conexion.ObtenerConexion();

            var usuario = await con.QueryFirstOrDefaultAsync<Usuario>(
                "sp_LoginUsuario",
                new
                {
                    NombreUser = request.NombreUser,
                    Clave = AuthHelper.EncriptarClave(request.Clave)
                },
                commandType: System.Data.CommandType.StoredProcedure
            );

            if (usuario == null) return null;

            return new LoginResponseDTO
            {
                Token = _authHelper.GenerarToken(usuario),
                NombreCompleto = usuario.NombreCompleto,
                Rol = usuario.Rol,
                IdUsuario = usuario.IdUsuario
            };
        }
    }
}
