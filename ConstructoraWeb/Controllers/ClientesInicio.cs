using Microsoft.AspNetCore.Mvc;

namespace ConstructoraWeb.Controllers
{
    public class ClientesInicioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Contactos()
        {
            return View();
        }

    }
}
