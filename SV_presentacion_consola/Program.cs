using SV_presentaciones_lib.implementaciones;

Console.WriteLine("cns_musica_negocio");

var datos = new Dictionary<string, object>();

datos["Url"] = "http://localhost:5132/Ventas/Consultar";

var comunicaciones = new Comunicaciones();

var respuesta =
    comunicaciones.Ejecutar<List<Comunicaciones>>(datos);

Console.WriteLine("Proceso terminado");