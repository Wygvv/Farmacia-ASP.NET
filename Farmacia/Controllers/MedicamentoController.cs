using Microsoft.AspNetCore.Mvc;

namespace Farmacia.Controllers
{
    public class MedicamentoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
