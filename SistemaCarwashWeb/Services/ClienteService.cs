using Dapper;
using SistemaCarwashWeb.DTOs;
using SistemaCarwashWeb.Helpers;
using SistemaCarwashWeb.Models;

namespace SistemaCarwashWeb.Services
{
    public class ClienteService
    {
        private readonly ConexionDB _conexion;

        public ClienteService(ConexionDB conexion)
        {
            _conexion = conexion;
        }

        public async Task<IEnumerable<Cliente>> ListarClientes(
            string busqueda = "")
        {
            using var con = _conexion.ObtenerConexion();
            return await con.QueryAsync<Cliente>(
                "sp_ListarClientes",
                new { Busqueda = busqueda },
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task<Cliente?> ObtenerPorId(int idCliente)
        {
            using var con = _conexion.ObtenerConexion();
            return await con.QueryFirstOrDefaultAsync<Cliente>(
                "sp_ObtenerClientePorId",
                new { IdCliente = idCliente },
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task<bool> GuardarCliente(ClienteRequestDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Nombre)) return false;

            using var con = _conexion.ObtenerConexion();
            var filas = await con.ExecuteAsync(
                "sp_GuardarCliente",
                new
                {
                    Nombre = dto.Nombre,
                    Telefono = dto.Telefono,
                    Email = dto.Email
                },
                commandType: System.Data.CommandType.StoredProcedure
            );
            return filas > 0;
        }

        public async Task<bool> EditarCliente(int idCliente,
            ClienteRequestDTO dto)
        {
            if (idCliente <= 0 || string.IsNullOrEmpty(dto.Nombre))
                return false;

            using var con = _conexion.ObtenerConexion();
            var filas = await con.ExecuteAsync(
                "sp_EditarCliente",
                new
                {
                    IdCliente = idCliente,
                    Nombre = dto.Nombre,
                    Telefono = dto.Telefono,
                    Email = dto.Email
                },
                commandType: System.Data.CommandType.StoredProcedure
            );
            return filas > 0;
        }

        public async Task<bool> EliminarCliente(int idCliente)
        {
            if (idCliente <= 0) return false;

            using var con = _conexion.ObtenerConexion();
            var filas = await con.ExecuteAsync(
                "sp_EliminarCliente",
                new { IdCliente = idCliente },
                commandType: System.Data.CommandType.StoredProcedure
            );
            return filas >= 0;
        }

        public async Task<int> ObtenerVisitasMes(int idCliente)
        {
            using var con = _conexion.ObtenerConexion();
            return await con.ExecuteScalarAsync<int>(
                "sp_GetVisitasMesActual",
                new { IdCliente = idCliente },
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Servicio>> ListarServicios()
        {
            using var con = _conexion.ObtenerConexion();
            return await con.QueryAsync<Servicio>(
                "sp_ListarServicios",
                commandType: System.Data.CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Bebida>> ListarBebidas()
        {
            using var con = _conexion.ObtenerConexion();
            return await con.QueryAsync<Bebida>(
                "sp_ListarBebidas",
                commandType: System.Data.CommandType.StoredProcedure
            );
        }
    }
}