namespace Ferreteria;

public interface IObservadorStock
{
    void StockBajo(string producto, int stock);
}

public class AreaCompras : IObservadorStock
{
    public void StockBajo(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente : IObservadorStock
{
    public void StockBajo(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora : IObservadorStock
{
    public void StockBajo(string producto, int stock)
        => Console.WriteLine(
            $"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {producto}: {stock}");
}

public class ProveedorCorreo : IObservadorStock
{
    public void StockBajo(string producto, int stock)
        => Console.WriteLine($"[Correo al proveedor] Reponer {producto}: quedan {stock}");
}
