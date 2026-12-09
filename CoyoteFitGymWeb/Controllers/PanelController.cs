using CoyoteFitGymWeb.Data;
using CoyoteFitGymWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoyoteFitGymWeb.Controllers
{
    public class PanelController : Controller
    {
        private readonly AppDbContext _context;

        public PanelController(AppDbContext context)
        {
            _context = context;
        }

        // Los indicadores de socios y membresías son reales; ingresos y ventas siguen como maqueta.
        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var limite = hoy.AddDays(8);
            var noBaja = _context.Socios.Where(s => s.Estado != "Baja");

            var vm = new PanelViewModel
            {
                SociosActivos = await noBaja.CountAsync(s => s.FechaVencimiento >= hoy),
                MembresiasPorVencer = await noBaja.CountAsync(s => s.FechaVencimiento >= hoy && s.FechaVencimiento < limite),
                Pendientes = await noBaja
                    .Where(s => s.FechaVencimiento < limite)
                    .OrderBy(s => s.FechaVencimiento)
                    .Take(10)
                    .ToListAsync()
            };
            return View(vm);
        }
    }
}
