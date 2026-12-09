using Consultorio;

// Único lugar donde se registran los canales disponibles.
var servicio = new ServicioCitas(new Dictionary<string, CreadorCanal>
{
    ["correo"] = new CreadorCorreo(),
    ["sms"] = new CreadorSms(),
    ["whatsapp"] = new CreadorWhatsApp(),
    ["telegram"] = new CreadorTelegram()
});

servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

try
{
    servicio.ConfirmarCita("Rosa Paz", "rosa", "paloma");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
