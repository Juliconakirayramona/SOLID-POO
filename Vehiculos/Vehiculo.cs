namespace Vehiculos
{
	public abstract class Vehiculo
	{
		public String Marca { get; set; }
		private Int32 Velocidad { get; set; }

		public void Acelerar(Int32 incremento)
		{
			Velocidad += incremento;
			Console.WriteLine($"El vehículo ha acelerado. Velocidad actual: {Velocidad} km/h");
		}
		public abstract void Encender();
		//public virtual abstract void Encender2();
		public void MostrarInformacion()
		{
			Console.WriteLine($"Marca: {Marca}");
		}
	}
}
