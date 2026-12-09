using Microsoft.AspNetCore.Mvc;

namespace CoyoteFitGymWeb.Controllers
{
    // Maqueta: portal del socio (PANT-05 Clases, PANT-07 Catálogo móvil, PANT-08 Mi perfil móvil).
    public class PortalController : Controller
    {
        public IActionResult Perfil() => View();
        public IActionResult Clases() => View();
        public IActionResult Catalogo() => View();
    }
}
