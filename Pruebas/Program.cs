using Consultorio;
using Farmacia;
using Ferreteria;

int fallos = 0;

void Verificar(string nombre, bool condicion)
{
    Console.WriteLine($"{(condicion ? "OK   " : "FALLA")} {nombre}");
    if (!condicion) fallos++;
}

string Capturar(Action accion)
{
    var original = Console.Out;
    var salida = new StringWriter();
    Console.SetOut(salida);
    try { accion(); }
    finally { Console.SetOut(original); }
    return salida.ToString();
}

// Caso 1
ModuloVentas ventas = null!;
ModuloAdministracion administracion = null!;
var lectura = Capturar(() =>
{
    ventas = new ModuloVentas();
    _ = new ModuloReportes();
    administracion = new ModuloAdministracion();
});
Verificar("Caso 1: la configuración se lee una sola vez",
    lectura.Split("Leyendo").Length - 1 == 1);
administracion.CambiarImpuesto(0.15m);
Verificar("Caso 1: ventas ve el cambio de administración",
    ventas.TotalConImpuesto(100m) == 115m);
Verificar("Caso 1: reportes ve el cambio de administración",
    new ModuloReportes().Encabezado().Contains("15"));

// Caso 2
var servicio = new ServicioCitas(new Dictionary<string, CreadorCanal>
{
    ["sms"] = new CreadorSms(),
    ["telegram"] = new CreadorTelegram()
});
Verificar("Caso 2: Telegram envía el aviso",
    Capturar(() => servicio.ConfirmarCita("Pedro", "pedro_j", "telegram"))
        .StartsWith("Telegram a @pedro_j"));
var sms = Capturar(() => servicio.CancelarCita("Luis Vaca", "70012345", "sms")).TrimEnd();
Verificar("Caso 2: el SMS se recorta a 40 caracteres",
    sms.Substring("SMS a 70012345: ".Length).Length == 40);
string error = "";
try { servicio.ConfirmarCita("Rosa", "rosa", "paloma"); }
catch (ArgumentException ex) { error = ex.Message; }
Verificar("Caso 2: un canal inexistente produce un error claro",
    error == "El canal 'paloma' no existe.");

// Caso 3
var producto = new Producto("Clavos", stock: 12, stockMinimo: 10);
var panel = new PanelGerente();
producto.Suscribir(panel);
producto.Suscribir(new ProveedorCorreo());
Verificar("Caso 3: sin aviso si el stock no baja del mínimo",
    Capturar(() => producto.Vender(2)) == "");
var avisos = Capturar(() => producto.Vender(1));
Verificar("Caso 3: avisa al panel y al proveedor",
    avisos.Contains("[Panel]") && avisos.Contains("[Correo al proveedor]"));
producto.Desuscribir(panel);
avisos = Capturar(() => producto.Vender(1));
Verificar("Caso 3: el panel dado de baja ya no recibe avisos",
    !avisos.Contains("[Panel]") && avisos.Contains("[Correo al proveedor]"));

Console.WriteLine(fallos == 0 ? "Todas las pruebas pasaron." : $"Pruebas fallidas: {fallos}");
return fallos == 0 ? 0 : 1;
