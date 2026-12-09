using Ferreteria;

var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
var panel = new PanelGerente();

cemento.Suscribir(new AreaCompras());
cemento.Suscribir(panel);
cemento.Suscribir(new Bitacora());
cemento.Suscribir(new ProveedorCorreo());

cemento.Vender(1);
cemento.Vender(3);

Console.WriteLine("--- El panel del gerente deja de recibir avisos ---");
cemento.Desuscribir(panel);
cemento.Vender(1);
