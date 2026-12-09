namespace Consultorio;

public class ServicioCitas
{
    private readonly IReadOnlyDictionary<string, CreadorCanal> creadores;

    public ServicioCitas(IReadOnlyDictionary<string, CreadorCanal> creadores)
        => this.creadores = creadores;

    public void ConfirmarCita(string paciente, string contacto, string canal)
        => Avisar(canal, contacto, $"Estimado/a {paciente}, su cita fue confirmada.");

    public void CancelarCita(string paciente, string contacto, string canal)
        => Avisar(canal, contacto, $"Estimado/a {paciente}, su cita fue cancelada.");

    private void Avisar(string canal, string contacto, string mensaje)
    {
        if (!creadores.TryGetValue(canal, out var creador))
            throw new ArgumentException($"El canal '{canal}' no existe.");

        creador.Notificar(contacto, mensaje);
    }
}
