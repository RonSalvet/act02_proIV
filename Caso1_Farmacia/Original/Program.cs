var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

public class Configuracion
{
    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    public Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}

public class ModuloVentas
{
    private readonly Configuracion config = new Configuracion();

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private readonly Configuracion config = new Configuracion();

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private readonly Configuracion config = new Configuracion();

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}
