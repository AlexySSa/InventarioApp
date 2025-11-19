using InventarioApp.Forms;
using InventarioApp.Repositories;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace InventarioApp.Forms
{
    public class frmLogin : Form
    {
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private TextBox txtContrasena;
        private Button btnIniciarSesion;

        private readonly UsuarioRepository repo = new UsuarioRepository();

        public frmLogin()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Inicio de sesión";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 340;
            this.Height = 220;

            lblUsuario = new Label();
            lblUsuario.Text = "Usuario:";
            lblUsuario.Left = 20;
            lblUsuario.Top = 30;
            lblUsuario.Width = 80;

            txtUsuario = new TextBox();
            txtUsuario.Left = 110;
            txtUsuario.Top = 28;
            txtUsuario.Width = 180;

            lblContrasena = new Label();
            lblContrasena.Text = "Contraseña:";
            lblContrasena.Left = 20;
            lblContrasena.Top = 70;
            lblContrasena.Width = 80;

            txtContrasena = new TextBox();
            txtContrasena.Left = 110;
            txtContrasena.Top = 68;
            txtContrasena.Width = 180;
            txtContrasena.UseSystemPasswordChar = true;

            btnIniciarSesion = new Button();
            btnIniciarSesion.Text = "Ingresar";
            btnIniciarSesion.Left = 110;
            btnIniciarSesion.Top = 110;
            btnIniciarSesion.Width = 100;
            btnIniciarSesion.Click += BtnIniciarSesion_Click;

            this.Controls.Add(lblUsuario);
            this.Controls.Add(txtUsuario);
            this.Controls.Add(lblContrasena);
            this.Controls.Add(txtContrasena);
            this.Controls.Add(btnIniciarSesion);
        }

        private string HashSha256(string texto)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(texto);
                byte[] hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();

                foreach (var b in hash)
                {
                    sb.Append(b.ToString("X2"));
                }

                return sb.ToString();
            }
        }

        private void BtnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            string hash = HashSha256(clave);
            var user = repo.ObtenerPorUsuarioYHash(usuario, hash);

            if (user != null)
            {
                var frm = new frmRegistrarProducto();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }
    }
}
