namespace Ferreteria;

// Sujeto: solo conoce la interfaz IObservadorStock.
public class Producto
{
    private readonly List<IObservadorStock> observadores = new();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Suscribir(IObservadorStock observador) => observadores.Add(observador);

    public void Desuscribir(IObservadorStock observador) => observadores.Remove(observador);

    public void Vender(int cantidad)
    {
        Stock -= cantidad;

        if (Stock < StockMinimo)
            Notificar();
    }

    private void Notificar()
    {
        // ToArray permite que un observador se dé de baja mientras es avisado.
        foreach (var observador in observadores.ToArray())
            observador.StockBajo(Nombre, Stock);
    }
}
