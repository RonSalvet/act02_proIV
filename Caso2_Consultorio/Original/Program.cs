var servicio = new ServicioCitas();
servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

public class ServicioCitas
{
    public void ConfirmarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";

        if (canal == "correo")
        {
            Console.WriteLine($"Conectando al servidor de correo...");
            Console.WriteLine($"Correo a {contacto}: {mensaje}");
        }
        else if (canal == "sms")
        {
            string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
            Console.WriteLine($"SMS a {contacto}: {corto}");
        }
        else if (canal == "whatsapp")
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }

    public void CancelarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";

        if (canal == "correo")
        {
            Console.WriteLine($"Conectando al servidor de correo...");
            Console.WriteLine($"Correo a {contacto}: {mensaje}");
        }
        else if (canal == "sms")
        {
            string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
            Console.WriteLine($"SMS a {contacto}: {corto}");
        }
        else if (canal == "whatsapp")
        {
            Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
        }
    }
}
