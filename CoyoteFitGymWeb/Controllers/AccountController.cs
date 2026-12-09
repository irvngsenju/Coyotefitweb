using Microsoft.AspNetCore.Mvc;

namespace CoyoteFitGymWeb.Controllers
{
    // Maqueta: pantalla de inicio de sesión (PANT-01), aún sin autenticación real.
    public class AccountController : Controller
    {
        public IActionResult Login() => View();
    }
}
