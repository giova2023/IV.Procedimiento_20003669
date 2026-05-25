using System;
using System.Data.SqlClient;

namespace IV.Procedimiento_20003669
{
    class conexion
    {
        // Parámetros para la cadena de conexión
        public string servidor, db;
        public string cadena;

        // Función que tendrá la cadena de conexión
        // CAMBIO PROPIO: servidor (localdb)\MSSQLLocalDB con Windows Auth
        // según la conexión mostrada por el alumno. BD_Avanzada con BD_ (no DB_).
        public void conec()
        {
            servidor = @"(localdb)\MSSQLLocalDB";
            db       = "BD_Avanzada";
            cadena   = "server=" + servidor + ";database=" + db + ";integrated security=true;TrustServerCertificate=True";
        }
    }
}
