using Microsoft.AspNetCore.Mvc;

namespace Consultorio.Mvc.Controllers
{
    public class MedicosController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
