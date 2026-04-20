using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos
{
	public class Moto : Vehiculo
	{
		public override void Encender()
		{
			Console.WriteLine("La moto ha sido encendida.");
		}
	}
}
