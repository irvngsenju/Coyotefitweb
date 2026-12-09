using CoyoteFitGymWeb.Data;
using CoyoteFitGymWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoyoteFitGymWeb.Controllers
{
    public class MembresiasController : Controller
    {
        private readonly AppDbContext _context;

        public MembresiasController(AppDbContext context)
        {
            _context = context;
        }

        // Resumen de planes + socios con membresía por vencer o vencida
        public async Task<IActionResult> Index(string? filtro)
        {
            var hoy = DateTime.Today;
            var limite = hoy.AddDays(8);
            var noBaja = _context.Socios.Where(s => s.Estado != "Baja");

            var porPlan = await noBaja
                .GroupBy(s => s.TipoMembresia)
                .Select(g => new { Plan = g.Key, Total = g.Count() })
                .ToListAsync();

            var vm = new MembresiasViewModel
            {
                Filtro = filtro ?? "Todas",
                Vigentes = await noBaja.CountAsync(s => s.FechaVencimiento >= limite),
                PorVencer = await noBaja.CountAsync(s => s.FechaVencimiento >= hoy && s.FechaVencimiento < limite),
                Vencidas = await noBaja.CountAsync(s => s.FechaVencimiento < hoy),
                Planes = MembresiaPlanes.Todos
                    .Select(p => new PlanResumen
                    {
                        Plan = p,
                        SociosConPlan = porPlan
                            .Where(x => string.Equals(x.Plan, p.Nombre, StringComparison.OrdinalIgnoreCase))
                            .Sum(x => x.Total)
                    })
                    .ToList()
            };

            var pendientes = noBaja.Where(s => s.FechaVencimiento < limite);
            if (filtro == "PorVencer")
            {
                pendientes = pendientes.Where(s => s.FechaVencimiento >= hoy);
            }
            else if (filtro == "Vencidas")
            {
                pendientes = pendientes.Where(s => s.FechaVencimiento < hoy);
            }

            vm.Pendientes = await pendientes.OrderBy(s => s.FechaVencimiento).ToListAsync();
            return View(vm);
        }
    }
}
