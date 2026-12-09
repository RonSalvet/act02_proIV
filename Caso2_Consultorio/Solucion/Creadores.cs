namespace Consultorio;

// Creador abstracto: declara el método fábrica.
public abstract class CreadorCanal
{
    protected abstract ICanal CrearCanal();

    public void Notificar(string contacto, string mensaje)
        => CrearCanal().Enviar(contacto, mensaje);
}

// Creadores concretos: cada uno decide qué canal instanciar.
public class CreadorCorreo : CreadorCanal
{
    protected override ICanal CrearCanal() => new CanalCorreo();
}

public class CreadorSms : CreadorCanal
{
    protected override ICanal CrearCanal() => new CanalSms();
}

public class CreadorWhatsApp : CreadorCanal
{
    protected override ICanal CrearCanal() => new CanalWhatsApp();
}

public class CreadorTelegram : CreadorCanal
{
    protected override ICanal CrearCanal() => new CanalTelegram();
}
