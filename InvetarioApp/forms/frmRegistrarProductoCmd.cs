using System;
using System.Windows.Forms;
using InventarioApp.Models;
using InventarioApp.Repositories;

namespace InventarioApp.Forms
{
    public class frmRegistrarProductoCmd : Form
    {
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private TextBox txtCategoria;
        private TextBox txtPrecioUnitario;
        private TextBox txtCantidad;
        private TextBox txtStockMinimo;
        private Button btnGuardar;

        private readonly ProductoRepository repo = new ProductoRepository();
        private readonly Producto producto;

        public frmRegistrarProductoCmd(Producto productoEditar)
        {
            producto = productoEditar;
            InicializarComponentes();
            CargarDatos();
        }

        private void InicializarComponentes()
        {
            this.Text = "Editar producto";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 400;
            this.Height = 350;

            int leftLabel = 20;
            int leftText = 140;
            int top = 20;
            int sep = 30;

            Label lblNombre = new Label { Text = "Nombre:", Left = leftLabel, Top = top, Width = 110 };
            txtNombre = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            Label lblCodigo = new Label { Text = "Código:", Left = leftLabel, Top = top, Width = 110 };
            txtCodigo = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            Label lblCategoria = new Label { Text = "Categoría:", Left = leftLabel, Top = top, Width = 110 };
            txtCategoria = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            Label lblPrecio = new Label { Text = "Precio unitario:", Left = leftLabel, Top = top, Width = 110 };
            txtPrecioUnitario = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            Label lblCantidad = new Label { Text = "Cantidad:", Left = leftLabel, Top = top, Width = 110 };
            txtCantidad = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            Label lblStock = new Label { Text = "Stock mínimo:", Left = leftLabel, Top = top, Width = 110 };
            txtStockMinimo = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            btnGuardar = new Button
            {
                Text = "Guardar",
                Left = leftText,
                Top = top,
                Width = 100
            };
            btnGuardar.Click += BtnGuardar_Click;

            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblCodigo);
            this.Controls.Add(txtCodigo);
            this.Controls.Add(lblCategoria);
            this.Controls.Add(txtCategoria);
            this.Controls.Add(lblPrecio);
            this.Controls.Add(txtPrecioUnitario);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(txtCantidad);
            this.Controls.Add(lblStock);
            this.Controls.Add(txtStockMinimo);
            this.Controls.Add(btnGuardar);
        }

        private void CargarDatos()
        {
            txtNombre.Text = producto.Nombre;
            txtCodigo.Text = producto.Codigo;
            txtCategoria.Text = producto.Categoria;
            txtPrecioUnitario.Text = producto.PrecioUnitario.ToString();
            txtCantidad.Text = producto.Cantidad.ToString();
            txtStockMinimo.Text = producto.StockMinimo.ToString();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) ||
                !int.TryParse(txtCantidad.Text, out int cantidad) ||
                !int.TryParse(txtStockMinimo.Text, out int stockMin))
            {
                MessageBox.Show("Revise los campos numéricos.");
                return;
            }

            producto.Nombre = txtNombre.Text;
            producto.Codigo = txtCodigo.Text;
            producto.Categoria = txtCategoria.Text;
            producto.PrecioUnitario = precio;
            producto.Cantidad = cantidad;
            producto.StockMinimo = stockMin;

            repo.Actualizar(producto);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
