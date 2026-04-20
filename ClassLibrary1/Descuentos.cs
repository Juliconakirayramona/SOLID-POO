using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
	public class Descuentos
	{
		public void DescuentoRegular()
		{
			Cliente cliente = new Cliente();
			if (cliente.TipoCliente == "Regular")
			{
				Console.WriteLine("El cliente es regular, no se aplica descuento.");
			}
		}
		public void DescuentoPremium()
		{
			Cliente cliente = new Cliente();
			if (cliente.TipoCliente == "Premium")
			{
				Console.WriteLine("El cliente es Premium, se aplica descuento del 10%.");
			}
		}
		public void DescuentoVIP()
		{
			Cliente cliente = new Cliente();
			if (cliente.TipoCliente == "VIP")
			{
				Console.WriteLine("El cliente es VIP, se aplica descuento del 20%.");
			}
		}
	}
}
