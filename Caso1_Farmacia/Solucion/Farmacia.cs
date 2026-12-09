namespace Farmacia;

// Singleton: una sola instancia, creada la primera vez que se pide.
public sealed class Configuracion
{
    private static readonly Lazy<Configuracion> instancia =
        new Lazy<Configuracion>(() => new Configuracion());

    public static Configuracion Instancia => instancia.Value;

    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }
}

public class ModuloVentas
{
    private readonly Configuracion config = Configuracion.Instancia;

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private readonly Configuracion config = Configuracion.Instancia;

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private readonly Configuracion config = Configuracion.Instancia;

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}
