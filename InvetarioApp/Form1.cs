using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventarioLib;



namespace InvetarioApp
{
    public partial class Form1 : Form
    {
        Inventario inventario = new Inventario();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtNombre.Focus(); // opcional: regresa el cursor al primer campo
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
           
            string nombre = txtNombre.Text;
            double precio = double.Parse(txtPrecio.Text);
            int cantidad = int.Parse(txtCantidad.Text);

            Producto p = new Producto(nombre, precio, cantidad);
            inventario.AgregarProducto(p);

            lstProductos.Items.Add($"{nombre} - ${precio} - Cant: {cantidad}");

            lblValorTotal.Text = "Valor total: $" + inventario.CalcularValorInventario();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Ingresa el nombre del producto a eliminar");
                return;
            }

            if (inventario.EliminarProducto(nombre))
            {
                MessageBox.Show("Producto eliminado.");

                // Actualizar lista
                lstProductos.Items.Clear();
                foreach (var prod in inventario.ObtenerProductos())
                {
                    lstProductos.Items.Add($"{prod.Nombre} - ${prod.Precio} - Cant: {prod.Cantidad}");
                }
            }
            else
            {
                MessageBox.Show("Producto no encontrado.");
            }

            LimpiarCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Ingresa el nombre del producto");
                return;
            }

            var p = inventario.BuscarProducto(nombre);

            if (p != null)
            {
                MessageBox.Show($"Encontrado:\nNombre: {p.Nombre}\nPrecio: ${p.Precio}\nCantidad: {p.Cantidad}");
            }
            else
            {
                MessageBox.Show("Producto no encontrado.");
            }

            LimpiarCampos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void uigiiuiu(object sender, EventArgs e)
        {

        }
    }
    }

