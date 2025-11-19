using System.Linq;
using RepoDb;
using InventarioApp.Data;
using InventarioApp.Models;

namespace InventarioApp.Repositories
{
    public class UsuarioRepository
    {
        public Usuario ObtenerPorUsuarioYHash(string usuario, string hash)
        {
            using (var con = Conexion.ObtenerConexion())
            {
                return con.Query<Usuario>(u =>
                    u.UsuarioNombre == usuario &&
                    u.ContrasenaHash == hash).FirstOrDefault();
            }
        }
    }
}
