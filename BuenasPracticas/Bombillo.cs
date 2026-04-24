using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuenasPracticas
{
	public class Bombillo : IDispositivo
	{
		public void Presionar()
		{
			Console.WriteLine("El bombillo está encendido.");
		}
	}
	public interface IDispositivo
	{
		void Presionar();
	}
	public class Interruptor
	{
		private IDispositivo dispositivo;
		public Interruptor(IDispositivo dispositivo)
		{
			this.dispositivo = dispositivo;
		}
		public void Presionar()
		{
			dispositivo.Presionar();
		}
	}
}
