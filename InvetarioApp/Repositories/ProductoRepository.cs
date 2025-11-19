using System.Collections.Generic;
using RepoDb;
using InventarioApp.Data;
using InventarioApp.Models;

namespace InventarioApp.Repositories
{
    public class ProductoRepository
    {
        public IEnumerable<Producto> ObtenerTodos()
        {
            using (var con = Conexion.ObtenerConexion())
            {
                return con.QueryAll<Producto>();
            }
        }

        public void Insertar(Producto producto)
        {
            using (var con = Conexion.ObtenerConexion())
            {
                con.Insert(producto);
            }
        }

        public void Actualizar(Producto producto)
        {
            using (var con = Conexion.ObtenerConexion())
            {
                con.Update(producto);
            }
        }
    }
}
