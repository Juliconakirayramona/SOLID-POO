using System.Collections.Generic;

namespace ClassLibrary1
{
	public class Pedido
	{
		public Int32 Id { get; set; }
		public List<Producto> ListaProductos { get; set; } = new List<Producto>();
		public Cliente Cliente { get; set; } 

		public void AgregarProducto(Producto producto)
		{
			ListaProductos.Add(producto);
		}
	}
}
