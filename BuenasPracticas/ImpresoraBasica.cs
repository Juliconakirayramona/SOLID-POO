using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuenasPracticas
{
	public interface IImpresoraMuntifional
	{
		void Imprimir();
		void Enviarfax();
		void Escanear();
	}
	public interface IImpresora
	{
		void Imprimir();
	}
	public class ImpresoraBasica : IImpresora
	{
		public void Imprimir()
		{
			Console.WriteLine("Imprimiendo documento...");
		}
	}
	public class ImpresoraTecnologica : IImpresoraMuntifional
	{
		public void Imprimir()
		{
		Console.WriteLine("Imprimiendo documento...");
		}
		public void Enviarfax()
		{
			Console.WriteLine("Enviando Fax...");
		}
		public void Escanear()
		{
			Console.WriteLine("Escaneando...");
		}
	}
}
