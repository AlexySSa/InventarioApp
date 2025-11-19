using System.Data.SqlClient;

namespace InventarioApp.Data
{
    public static class Conexion
    {
        private const string CadenaConexion =
            "Server=MSI\\SQLEXPRESS;Database=InventarioDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}
