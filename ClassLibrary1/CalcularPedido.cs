using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
	public class CalcularPedido
	{

		public Decimal CalcularTotal(Pedido pedido)
		{
			Decimal total = pedido.ListaProductos.Sum(p => p.Precio * p.Cantidad);
			return total;
		}
	}
}
