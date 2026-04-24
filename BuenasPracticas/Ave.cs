using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuenasPracticas
{
	public class Ave
	{
		public virtual void Comer()
		{
			Console.WriteLine("El ave está comiendo.");
		}
	}
	public interface IAve
	{
		void Volar();
	}

	public class  Pinguino : Ave
	{
		public override void Comer()
		{
			base.Comer();
		}
	}		
}
