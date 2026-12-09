using Microsoft.AspNetCore.Mvc;

namespace CoyoteFitGymWeb.Controllers
{
    // Maqueta: solo muestra la pantalla del mockup, aún sin funcionalidad.
    public class CuentasController : Controller
    {
        public IActionResult Index() => View();
    }
}
