using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuenasPracticas
{
	public interface IPago
	{
		void RealizarPago();
	}
	public class PagoTarjeta : IPago
	{
		public void RealizarPago()
		{
			Console.WriteLine("Realizando pago con tarjeta.");
		}
	}
	public class PagoEfectivo : IPago
	{
		public void RealizarPago()
		{
			Console.WriteLine("Realizando pago en efectivo.");
		}
	}
	public class PagoOnline : IPago
	{
		public void RealizarPago()
		{
			Console.WriteLine("Realizando pago online.");
		}
	}
}
