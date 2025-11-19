namespace InventarioApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string UsuarioNombre { get; set; }
        public string ContrasenaHash { get; set; }
    }
}
