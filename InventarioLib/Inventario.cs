using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace InventarioLib
{
    public class Inventario
    {
        private List<Producto> productos = new List<Producto>();

        public void AgregarProducto(Producto p)
        {
            productos.Add(p);
        }

        public bool EliminarProducto(string nombre)
        {
            var p = productos.FirstOrDefault(x => x.Nombre == nombre);
            if (p != null)
            {
                productos.Remove(p);
                return true;
            }
            return false;
        }

        public Producto BuscarProducto(string nombre)
        {
            return productos.FirstOrDefault(x => x.Nombre == nombre);
        }

        public double CalcularValorInventario()
        {
            return productos.Sum(p => p.ValorTotal());
        }

        public List<Producto> ObtenerProductos()
        {
            return productos;
        }
    }
}