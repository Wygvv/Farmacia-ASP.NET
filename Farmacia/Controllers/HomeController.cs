using Farmacia.Data;
using Farmacia.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace Farmacia.Controllers
{
    public class HomeController : Controller
    {
        // Carrito compartido en memoria
        public static List<Medicamento> carrito = new List<Medicamento>();

        // Carga todos los medicamentos desde la BD
        public IActionResult Index()
        {
            List<Medicamento> lista = new List<Medicamento>();

            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = "SELECT * FROM medicamentos";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Medicamento()
                    {
                        id = reader.GetInt32("id"),
                        nombre = reader.GetString("nombre"),
                        precio = reader.GetInt32("precio"),
                        descripcion = reader["descripcion"].ToString(),
                        stock = reader.GetInt32("stock"),
                        imagen = reader["imagen"].ToString()
                    });
                }
            }

            return View(lista);
        }

        // Muestra la ficha técnica de un medicamento por id
        public IActionResult Details(int id)
        {
            Medicamento m = new Medicamento();

            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = "SELECT * FROM medicamentos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    m.id = reader.GetInt32("id");
                    m.nombre = reader.GetString("nombre");
                    m.precio = reader.GetInt32("precio");
                    m.descripcion = reader["descripcion"].ToString();
                    m.stock = reader.GetInt32("stock");
                    m.imagen = reader["imagen"].ToString();
                }
            }

            return View(m);
        }

        // GET: muestra el formulario de login
        public IActionResult Login()
        {
            return View();
        }

        // POST: valida credenciales y redirige al panel admin
        [HttpPost]
        public IActionResult Login(string usuario, string password)
        {
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = "SELECT * FROM admin WHERE usuario=@usuario AND password=@password";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@password", password);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return RedirectToAction("Index", "Medicamento");
                }
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        // Muestra los productos en el carrito
        public IActionResult Carrito()
        {
            return View(carrito);
        }

        // Busca el producto por id y lo agrega al carrito
        public IActionResult AgregarCarrito(int id)
        {
            Medicamento m = new Medicamento();

            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = "SELECT * FROM medicamentos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    m.id = reader.GetInt32("id");
                    m.nombre = reader.GetString("nombre");
                    m.precio = reader.GetInt32("precio");
                    m.descripcion = reader["descripcion"].ToString();
                    m.stock = reader.GetInt32("stock");
                    m.imagen = reader["imagen"].ToString();
                }
            }

            carrito.Add(m);
            return RedirectToAction("Carrito");
        }

        // Elimina un producto del carrito por id
        public IActionResult EliminarCarrito(int id)
        {
            Medicamento producto = carrito.FirstOrDefault(x => x.id == id);

            if (producto != null)
            {
                carrito.Remove(producto);
            }

            return RedirectToAction("Carrito");
        }

        // Descuenta stock de cada producto comprado y vacía el carrito
        public IActionResult Comprar()
        {
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                foreach (var item in carrito)
                {
                    string query = "UPDATE medicamentos SET stock = stock - 1 WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", item.id);
                    cmd.ExecuteNonQuery();
                }
            }

            carrito.Clear();
            return RedirectToAction("Index");
        }
    }
}