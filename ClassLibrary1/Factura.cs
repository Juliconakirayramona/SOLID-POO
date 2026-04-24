namespace ClassLibrary1
{
	public class Factura
	{
		public decimal CalcularTotal()
		{
			return 100;
		}
		public void GuardarEnDb()
		{
			Console.WriteLine("Factura guardada en la base de datos.");
		}
		public void Imprimir()
		{
			Console.WriteLine("Imprimiendo Factura.");
		}
	}
}
