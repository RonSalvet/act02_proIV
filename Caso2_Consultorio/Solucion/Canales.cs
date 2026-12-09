namespace Consultorio;

// Producto abstracto
public interface ICanal
{
    void Enviar(string contacto, string mensaje);
}

// Productos concretos
public class CanalCorreo : ICanal
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor de correo...");
        Console.WriteLine($"Correo a {contacto}: {mensaje}");
    }
}

public class CanalSms : ICanal
{
    private const int Limite = 40;

    public void Enviar(string contacto, string mensaje)
    {
        string corto = mensaje.Length > Limite ? mensaje.Substring(0, Limite) : mensaje;
        Console.WriteLine($"SMS a {contacto}: {corto}");
    }
}

public class CanalWhatsApp : ICanal
{
    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
}

public class CanalTelegram : ICanal
{
    public void Enviar(string contacto, string mensaje)
        => Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
}
