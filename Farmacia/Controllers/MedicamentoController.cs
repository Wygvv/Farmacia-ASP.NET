using Farmacia.Data;
using Farmacia.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace Farmacia.Controllers
{
    public class MedicamentoController : Controller
    {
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
                        descripcion = reader.GetString("descripcion"),
                        stock = reader.GetInt32("stock"),
                        imagen = reader["imagen"].ToString()
                    });
                }
            }

            return View(lista);
        }

        // GET: muestra el formulario para crear un medicamento
        public IActionResult Create()
        {
            return View();
        }

        // POST: inserta el nuevo medicamento en la BD
        [HttpPost]
        public IActionResult Create(Medicamento m)
        {
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = @"INSERT INTO medicamentos
                    (nombre,precio,descripcion,stock,imagen)
                    VALUES
                    (@nombre,@precio,@descripcion,@stock,@imagen)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", m.nombre);
                cmd.Parameters.AddWithValue("@precio", m.precio);
                cmd.Parameters.AddWithValue("@descripcion", m.descripcion);
                cmd.Parameters.AddWithValue("@stock", m.stock);
                cmd.Parameters.AddWithValue("@imagen", m.imagen);
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "El medicamento fue agregado correctamente.";
            return RedirectToAction("Index");
        }

        // GET: carga los datos del medicamento para editar
        public IActionResult Edit(int id)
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

        // POST: actualiza los datos del medicamento en la BD
        [HttpPost]
        public IActionResult Edit(Medicamento m)
        {
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = @"UPDATE medicamentos
                    SET
                    nombre=@nombre,
                    precio=@precio,
                    descripcion=@descripcion,
                    stock=@stock,
                    imagen=@imagen
                    WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", m.id);
                cmd.Parameters.AddWithValue("@nombre", m.nombre);
                cmd.Parameters.AddWithValue("@precio", m.precio);
                cmd.Parameters.AddWithValue("@descripcion", m.descripcion);
                cmd.Parameters.AddWithValue("@stock", m.stock);
                cmd.Parameters.AddWithValue("@imagen", m.imagen);
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "El medicamento fue editado correctamente.";
            return RedirectToAction("Index");
        }
        

        // Elimina un medicamento de la BD por id
        public IActionResult Delete(int id)
        {
            using (MySqlConnection conn = conexion.ObtenerConexion())
            {
                conn.Open();

                string query = "DELETE FROM medicamentos WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            TempData["Mensaje"] = "El medicamento fue eliminado correctamente.";
            return RedirectToAction("Index");
        }
    }
}