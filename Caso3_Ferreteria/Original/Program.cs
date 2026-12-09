var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
cemento.Vender(1);
cemento.Vender(3);

public class AreaCompras
{
    public void PedirReposicion(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente
{
    public void MostrarAlerta(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora
{
    public void Escribir(string texto)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} {texto}");
}

public class Producto
{
    private readonly AreaCompras compras = new AreaCompras();
    private readonly PanelGerente panel = new PanelGerente();
    private readonly Bitacora bitacora = new Bitacora();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Vender(int cantidad)
    {
        Stock -= cantidad;

        if (Stock < StockMinimo)
        {
            compras.PedirReposicion(Nombre, Stock);
            panel.MostrarAlerta(Nombre, Stock);
            bitacora.Escribir($"Stock bajo de {Nombre}: {Stock}");
        }
    }
}
