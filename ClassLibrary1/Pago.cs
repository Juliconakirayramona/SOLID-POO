using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalasPracticas
{
	public class Pago
	{
		public void ProcesarPago(String tipo)
		{
			if (tipo == "Efectivo")
			{
				Console.WriteLine("Realizando pago en efectivo.");
			}
			if (tipo == "Tarjeta")
			{
				Console.WriteLine("Realizando pago en Tarjeta.");
			}
			if (tipo == "PayPal")
			{
				Console.WriteLine("Realizando pago en PayPal.");
			}
			if (tipo == "Nequi")
			{
				Console.WriteLine("Realizando pago en Nequi.");
			}
		}
	}
}
