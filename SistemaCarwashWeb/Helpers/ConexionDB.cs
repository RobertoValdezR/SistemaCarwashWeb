using Microsoft.Data.SqlClient;

namespace SistemaCarwashWeb.Helpers
{
    public class ConexionDB
    {
        private readonly IConfiguration _config;

        public ConexionDB(IConfiguration config)
        {
            _config = config;
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(
                _config.GetConnectionString("DefaultConnection"));
        }
    }
}