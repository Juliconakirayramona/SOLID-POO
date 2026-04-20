using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
	public class Notificacion
	{
		public void EnviarNotificacion()
		{
			Cliente cliente = new Cliente();
			Console.WriteLine($"Notificación enviada a cliente");
		}
	}
}
