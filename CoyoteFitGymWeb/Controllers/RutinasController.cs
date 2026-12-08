using CoyoteFitGymWeb.Data;
using CoyoteFitGymWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoyoteFitGymWeb.Controllers
{
    public class RutinasController : Controller
    {
        private readonly AppDbContext _context;

        public RutinasController(AppDbContext context)
        {
            _context = context;
        }

        // READ: Listado de rutinas con buscador y filtro de estado (Activa / Inactiva)
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var query = _context.Rutinas
                .Include(r => r.Socio)
                .Include(r => r.Ejercicios)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string filtro = buscar.Trim().ToLower();
                query = query.Where(r =>
                    r.Nombre.ToLower().Contains(filtro) ||
                    (r.Socio != null && r.Socio.NombreCompleto.ToLower().Contains(filtro)));
            }

            if (estado == "Activas")
            {
                query = query.Where(r => r.Activa);
            }
            else if (estado == "Inactivas")
            {
                query = query.Where(r => !r.Activa);
            }

            var lista = await query
                .OrderByDescending(r => r.IdRutina)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.EstadoSeleccionado = estado ?? "Todas";
            return View(lista);
        }

        // READ (Detalle): Muestra los ejercicios asignados de una rutina
        public async Task<IActionResult> Details(int id)
        {
            var rutina = await _context.Rutinas
                .Include(r => r.Socio)
                .Include(r => r.Ejercicios.OrderBy(e => e.Orden))
                .FirstOrDefaultAsync(r => r.IdRutina == id);

            if (rutina == null) return NotFound();

            return View(rutina);
        }

        // CREATE (GET): Formulario PANT-06 con dos filas iniciales como en el mockup
        public async Task<IActionResult> Create()
        {
            await CargarSociosAsync();

            var modelo = new Rutina
            {
                Ejercicios = new List<EjercicioRutina>
                {
                    new EjercicioRutina { Orden = 1, Series = 3, Repeticiones = 12 },
                    new EjercicioRutina { Orden = 2, Series = 3, Repeticiones = 12 }
                }
            };

            return View(modelo);
        }

        // CREATE (POST): Guarda la rutina y sus ejercicios validando RN-06
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rutina rutina)
        {
            // Limpiar filas completamente vacías si el usuario dejó alguna sin llenar
            rutina.Ejercicios = rutina.Ejercicios?
                .Where(e => !string.IsNullOrWhiteSpace(e.Nombre) || e.Series > 0 || e.Repeticiones > 0)
                .ToList() ?? new List<EjercicioRutina>();

            // Validación RN-06: al menos un ejercicio con series y repeticiones > 0
            if (rutina.Ejercicios.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "La rutina debe contener al menos un ejercicio (RN-06).");
            }

            if (!ModelState.IsValid)
            {
                // Garantizar que haya al menos una fila visible si se vaciaron todas
                if (rutina.Ejercicios.Count == 0)
                {
                    rutina.Ejercicios.Add(new EjercicioRutina { Orden = 1, Series = 3, Repeticiones = 10 });
                }
                await CargarSociosAsync(rutina.IdSocio);
                return View(rutina);
            }

            for (int i = 0; i < rutina.Ejercicios.Count; i++)
            {
                rutina.Ejercicios[i].Orden = i + 1;
            }

            rutina.FechaCreacion = DateTime.Today;
            rutina.Activa = true;

            _context.Rutinas.Add(rutina);
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"Rutina '{rutina.Nombre}' creada y asignada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE (GET): Carga el formulario PANT-06 con los datos actuales de la rutina
        public async Task<IActionResult> Edit(int id)
        {
            var rutina = await _context.Rutinas
                .Include(r => r.Ejercicios.OrderBy(e => e.Orden))
                .FirstOrDefaultAsync(r => r.IdRutina == id);

            if (rutina == null) return NotFound();

            if (rutina.Ejercicios.Count == 0)
            {
                rutina.Ejercicios.Add(new EjercicioRutina { Orden = 1, Series = 3, Repeticiones = 10 });
            }

            await CargarSociosAsync(rutina.IdSocio);
            return View(rutina);
        }

        // UPDATE (POST): Actualiza datos de la rutina y sincroniza la tabla de ejercicios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Rutina rutina)
        {
            if (id != rutina.IdRutina) return BadRequest();

            rutina.Ejercicios = rutina.Ejercicios?
                .Where(e => !string.IsNullOrWhiteSpace(e.Nombre) || e.Series > 0 || e.Repeticiones > 0)
                .ToList() ?? new List<EjercicioRutina>();

            if (rutina.Ejercicios.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "La rutina debe contener al menos un ejercicio (RN-06).");
            }

            if (!ModelState.IsValid)
            {
                if (rutina.Ejercicios.Count == 0)
                {
                    rutina.Ejercicios.Add(new EjercicioRutina { Orden = 1, Series = 3, Repeticiones = 10 });
                }
                await CargarSociosAsync(rutina.IdSocio);
                return View(rutina);
            }

            var rutinaDb = await _context.Rutinas
                .Include(r => r.Ejercicios)
                .FirstOrDefaultAsync(r => r.IdRutina == id);

            if (rutinaDb == null) return NotFound();

            rutinaDb.Nombre = rutina.Nombre;
            rutinaDb.IdSocio = rutina.IdSocio;

            // Reemplazar lista de ejercicios de forma limpia
            _context.EjerciciosRutina.RemoveRange(rutinaDb.Ejercicios);

            for (int i = 0; i < rutina.Ejercicios.Count; i++)
            {
                rutinaDb.Ejercicios.Add(new EjercicioRutina
                {
                    Orden = i + 1,
                    Nombre = rutina.Ejercicios[i].Nombre,
                    Series = rutina.Ejercicios[i].Series,
                    Repeticiones = rutina.Ejercicios[i].Repeticiones
                });
            }

            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"Rutina '{rutinaDb.Nombre}' actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // SOFT DELETE (Inactivar): Cambia Activa = false sin eliminar de SQL Server
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inactivar(int id)
        {
            var rutina = await _context.Rutinas.FindAsync(id);
            if (rutina == null) return NotFound();

            rutina.Activa = false;
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"La rutina '{rutina.Nombre}' fue inactivada (baja lógica).";
            return RedirectToAction(nameof(Index));
        }

        // REACTIVAR: Restaura una rutina inactiva
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(int id)
        {
            var rutina = await _context.Rutinas.FindAsync(id);
            if (rutina == null) return NotFound();

            rutina.Activa = true;
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"La rutina '{rutina.Nombre}' fue reactivada.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarSociosAsync(int? socioSeleccionado = null)
        {
            var socios = await _context.Socios
                .Where(s => s.Estado != "Baja")
                .OrderBy(s => s.NombreCompleto)
                .Select(s => new
                {
                    s.IdSocio,
                    Texto = $"{s.NombreCompleto} (#{s.IdSocio})"
                })
                .ToListAsync();

            ViewBag.Socios = new SelectList(socios, "IdSocio", "Texto", socioSeleccionado);
        }
    }
}