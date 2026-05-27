namespace Farmacia.Models
{
    public class Medicamento
    {
        public int id { get; set; }

        public string nombre { get; set; }

        public int precio { get; set; }

        public string descripcion { get; set; }

        public int stock { get; set; }

        public string imagen { get; set; }
    }
}