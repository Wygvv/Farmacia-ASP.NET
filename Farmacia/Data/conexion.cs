using MySql.Data.MySqlClient;

namespace Farmacia.Data
{
    public class conexion
    {
        // Retorna una conexión a la base de datos MySQL
        public static MySqlConnection ObtenerConexion()
        {
            MySqlConnection conn = new MySqlConnection(
                "server=localhost;database=farmacia;user=root;password=Perla100");

            return conn;
        }
    }
}