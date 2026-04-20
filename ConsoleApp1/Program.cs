using ClassLibrary1;
using System.IO.Compression;
using System.Xml;
using Vehiculos;

class Pogram
{
	static void Main(string[] args)
	{
		//Pedido pedido1 = new Pedido();
		//Pedido pedido2 = new Pedido();
		//Pedido pedido3 = new Pedido();
		//Pedido pedido4 = new Pedido();
		//Pedido pedido5 = new Pedido();
		//Pedido pedido6 = new Pedido();
		//Pedido pedido7 = new Pedido();
		//Pedido pedido8 = new Pedido();

		//pedido1.Id = 1;
		//pedido1.Cliente = new Cliente { Nombre = "Julián", TipoCliente = "Regular" };
		//pedido1.AgregarProducto(new Producto { Nombre = "Cepillo", Precio = 1000m, Cantidad = 2 });
		//pedido1.AgregarProducto(new Producto { Nombre = "Arroz", Precio = 2000000m, Cantidad = 4 });
		//pedido1.AgregarProducto(new Producto { Nombre = "Carne", Precio = 90000m, Cantidad = 6 });

		//pedido2.Id = 2;
		//pedido2.Cliente = new Cliente { Nombre = "Pedro", TipoCliente = "Vip" };
		//pedido2.AgregarProducto(new Producto { Nombre = "Cepillo", Precio = 1000m, Cantidad = 2 });

		//pedido6.Id = 3;
		//pedido6.Cliente = new Cliente { Nombre = "Julián", TipoCliente = "Regular" };
		//pedido6.AgregarProducto(new Producto { Nombre = "Cepillo", Precio = 1000m, Cantidad = 2 });

		//pedido8.Id = 4;
		//pedido8.Cliente = new Cliente { Nombre = "Julián", TipoCliente = "Regular" };
		//pedido8.AgregarProducto(new Producto { Nombre = "Cepillo", Precio = 1000m, Cantidad = 2 });

		//CalcularPedido calcularPedido = new CalcularPedido();
		//Decimal totalPedido1 = calcularPedido.CalcularTotal(pedido1);
		//Console.WriteLine("Pedido total: "+ totalPedido1);

		Carro carro  = new Carro();
		carro.Encender();
		carro.Marca = "Toyota";
		carro.Acelerar(50);
		carro.MostrarInformacion();

		Moto moto = new Moto();
		moto.Encender();
		moto.Marca = "Honda";
		moto.Acelerar(20);
		moto.MostrarInformacion();

		string ruta = @"C:\Users\jgarciag\Downloads\newtonsoft.json.13.0.5-beta1.nupkg";
		using var archive = ZipFile.OpenRead(ruta);

		var nuspecEntry = archive.Entries
			 .FirstOrDefault(e => e.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase));

		if (nuspecEntry != null)
		{
			XmlDocument xml = new XmlDocument();

			using var stream = nuspecEntry.Open();
			xml.Load(stream);

			XmlNamespaceManager nsManager = new XmlNamespaceManager(xml.NameTable);
			nsManager.AddNamespace("ns", "http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd");

			XmlNode idNode = xml.SelectSingleNode("//ns:metadata/ns:id", nsManager);
			XmlNode versionNode = xml.SelectSingleNode("//ns:metadata/ns:version", nsManager);

			Console.WriteLine("Paquete: " + idNode?.InnerText);
			Console.WriteLine("Versión: " + versionNode?.InnerText);

		}
	}
}
