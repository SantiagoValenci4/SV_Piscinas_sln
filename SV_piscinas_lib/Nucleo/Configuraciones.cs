namespace SV_piscinas_lib.nucleo
{
    public class Configuraciones
    {
        public static string obtener(string clave)
        {
            return "server=localhost\\SQLEXPRESS;database=db_piscina;Integrated Security=True;TrustServerCertificate=true;";
        }
    }
}
