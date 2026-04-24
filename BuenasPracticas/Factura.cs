namespace BuenasPracticas
{
	public class Factura
	{
		public decimal CalcularTotal()
		{
			return 100;
		}
	}
	public class FacturaRepository
	{
		public void GuardarEnDb(Factura factura)
		{
			Console.WriteLine("Factura guardada en la base de datos.");
		}
	}
	public class FacturaPrinter
	{
		public void Imprimir(Factura factura)
		{
			Console.WriteLine("Imprimiendo Factura.");
		}
	}
}
