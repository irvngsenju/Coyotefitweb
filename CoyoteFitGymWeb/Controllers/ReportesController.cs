using Microsoft.AspNetCore.Mvc;

namespace CoyoteFitGymWeb.Controllers
{
    // Maqueta: solo muestra la pantalla del mockup, aún sin funcionalidad.
    public class ReportesController : Controller
    {
        public IActionResult Index() => View();
    }
}
