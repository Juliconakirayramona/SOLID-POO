using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalasPracticas
{
	public class Bombillo
	{
		public void Encender()
		{
			Console.WriteLine("El bombillo está encendido.");
		}
	}
	public class Interruptor
	{
		private Bombillo bombillo = new Bombillo();
		public void Presionar()
		{
			bombillo.Encender();
		}
	}
}
