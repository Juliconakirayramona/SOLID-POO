using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalasPracticas
{
	public class Ave
	{
		public void Volar()
		{
			Console.WriteLine("El ave está volando.");
		}
	}
	public class Pinguino : Ave
	{
		public new void Volar()
		{
			Console.WriteLine("El pingüino no puede volar.");
		}
	}
}
