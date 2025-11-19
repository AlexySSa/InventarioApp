using InventarioApp.Forms;
using InventarioApp.Models;
using InventarioApp.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventarioApp.Forms
{
    public class frmRegistrarProducto : Form
    {
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private TextBox txtCategoria;
        private TextBox txtPrecioUnitario;
        private TextBox txtCantidad;
        private TextBox txtStockMinimo;
        private Button btnAgregar;
        private DataGridView dgvRegistro;

        private readonly ProductoRepository repo = new ProductoRepository();

        public frmRegistrarProducto()
        {
            InicializarComponentes();
            CargarProductos();
        }

        private void InicializarComponentes()
        {
            this.Text = "Registro de productos";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 900;
            this.Height = 600;

            int leftLabel = 20;
            int leftText = 150;
            int top = 20;
            int sep = 30;

            // Nombre
            Label lblNombre = new Label { Text = "Nombre:", Left = leftLabel, Top = top, Width = 120 };
            txtNombre = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            // Código
            Label lblCodigo = new Label { Text = "Código:", Left = leftLabel, Top = top, Width = 120 };
            txtCodigo = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            // Categoría
            Label lblCategoria = new Label { Text = "Categoría:", Left = leftLabel, Top = top, Width = 120 };
            txtCategoria = new TextBox { Left = leftText, Top = top, Width = 200 };
            top += sep;

            // Precio unitario
            Label lblPrecio = new Label { Text = "Precio unitario:", Left = leftLabel, Top = top, Width = 120 };
            txtPrecioUnitario = new TextBox { Left = leftText, Top = top, Width = 200 };
            txtPrecioUnitario.KeyPress += SoloDecimal_KeyPress;
            top += sep;

            // Cantidad
            Label lblCantidad = new Label { Text = "Cantidad:", Left = leftLabel, Top = top, Width = 120 };
            txtCantidad = new TextBox { Left = leftText, Top = top, Width = 200 };
            txtCantidad.KeyPress += SoloEnteros_KeyPress;
            top += sep;

            // Stock mínimo
            Label lblStock = new Label { Text = "Stock mínimo:", Left = leftLabel, Top = top, Width = 120 };
            txtStockMinimo = new TextBox { Left = leftText, Top = top, Width = 200 };
            txtStockMinimo.KeyPress += SoloEnteros_KeyPress;
            top += sep;

            // Botón Agregar
            btnAgregar = new Button
            {
                Text = "Agregar",
                Left = leftText,
                Top = top,
                Width = 120
            };
            btnAgregar.Click += BtnAgregar_Click;

            // DataGridView
            dgvRegistro = new DataGridView
            {
                Left = 400,
                Top = 20,
                Width = 450,
                Height = 500,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvRegistro.CellDoubleClick += DgvRegistro_CellDoubleClick;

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
            this.Controls.Add(btnAgregar);
            this.Controls.Add(dgvRegistro);
        }

        private void CargarProductos()
        {
            dgvRegistro.DataSource = null;
            dgvRegistro.DataSource = repo.ObtenerTodos();
            PintarFilasPorStock();
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precio) ||
                !int.TryParse(txtCantidad.Text, out int cantidad) ||
                !int.TryParse(txtStockMinimo.Text, out int stockMin))
            {
                MessageBox.Show("Revise los campos numéricos.");
                return;
            }

            var p = new Producto
            {
                Nombre = txtNombre.Text,
                Codigo = txtCodigo.Text,
                Categoria = txtCategoria.Text,
                PrecioUnitario = precio,
                Cantidad = cantidad,
                StockMinimo = stockMin
            };

            repo.Insertar(p);
            LimpiarFormulario();
            CargarProductos();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtCodigo.Clear();
            txtCategoria.Clear();
            txtPrecioUnitario.Clear();
            txtCantidad.Clear();
            txtStockMinimo.Clear();
            txtNombre.Focus();
        }

        private void DgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var producto = dgvRegistro.Rows[e.RowIndex].DataBoundItem as Producto;
            if (producto == null) return;

            var frm = new frmRegistrarProductoCmd(producto);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
            }
        }

        private void SoloEnteros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SoloDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            var txt = sender as TextBox;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && txt != null && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void PintarFilasPorStock()
        {
            foreach (DataGridViewRow row in dgvRegistro.Rows)
            {
                if (row.DataBoundItem is Producto p)
                {
                    if (p.Cantidad < p.StockMinimo)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                }
            }
        }
    }
}
