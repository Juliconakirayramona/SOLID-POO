using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalasPracticas
{
	public interface IMultifuncional
	{
		void Imprimir();
		void Escanear();
		void EnviarFax();
	}
	public class ImpresoraBasica : IMultifuncional
	{
		public void Imprimir()
		{
			Console.WriteLine("Imprimiendo documento...");
		}
		public void Escanear()
		{
			throw new NotImplementedException("Esta impresora no tiene función de escaneo.");
		}
		public void EnviarFax()
		{
			throw new NotImplementedException("Esta impresora no tiene función de fax.");
		}
	}
}
