using System.Text.RegularExpressions;
using CoyoteFitGymWeb.Data;
using CoyoteFitGymWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoyoteFitGymWeb.Controllers
{
    public class SociosController : Controller
    {
        private const int TamPagina = 10;
        private readonly AppDbContext _context;

        public SociosController(AppDbContext context)
        {
            _context = context;
        }

        // READ: listado con búsqueda (nombre o ID), filtro de estado y paginación
        public async Task<IActionResult> Index(string? buscar, string? estado, int pagina = 1)
        {
            var hoy = DateTime.Today;
            var limite = hoy.AddDays(8); // "Por vencer" = vence dentro de los próximos 7 días

            var query = _context.Socios.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                string filtro = buscar.Trim().ToLower();
                if (int.TryParse(filtro.TrimStart('#'), out int idBuscado))
                {
                    query = query.Where(s => s.IdSocio == idBuscado || s.NombreCompleto.ToLower().Contains(filtro));
                }
                else
                {
                    query = query.Where(s => s.NombreCompleto.ToLower().Contains(filtro));
                }
            }

            switch (estado)
            {
                case "Vigente":
                    query = query.Where(s => s.Estado != "Baja" && s.FechaVencimiento >= limite);
                    break;
                case "PorVencer":
                    query = query.Where(s => s.Estado != "Baja" && s.FechaVencimiento >= hoy && s.FechaVencimiento < limite);
                    break;
                case "Vencida":
                    query = query.Where(s => s.Estado != "Baja" && s.FechaVencimiento < hoy);
                    break;
                case "Baja":
                    query = query.Where(s => s.Estado == "Baja");
                    break;
            }

            int total = await query.CountAsync();
            int paginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamPagina));
            pagina = Math.Clamp(pagina, 1, paginas);

            var lista = await query
                .OrderBy(s => s.NombreCompleto)
                .Skip((pagina - 1) * TamPagina)
                .Take(TamPagina)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.EstadoSeleccionado = estado ?? "Todos";
            ViewBag.Pagina = pagina;
            ViewBag.Paginas = paginas;
            ViewBag.Total = total;
            ViewBag.TamPagina = TamPagina;
            return View(lista);
        }

        // READ (Ficha del socio)
        public async Task<IActionResult> Details(int id)
        {
            var socio = await _context.Socios
                .Include(s => s.Rutinas)
                .FirstOrDefaultAsync(s => s.IdSocio == id);

            if (socio == null) return NotFound();
            return View(socio);
        }

        // CREATE
        public IActionResult Create()
        {
            CargarPlanes();
            return View(new Socio());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NombreCompleto,Telefono,Correo,FechaNacimiento,ContactoEmergencia,TipoMembresia")] Socio socio)
        {
            // El contacto de emergencia es opcional: si viene vacío se guarda "Sin especificar"
            ModelState.Remove(nameof(Socio.ContactoEmergencia));

            var plan = MembresiaPlanes.Buscar(socio.TipoMembresia);
            if (plan == null)
            {
                ModelState.AddModelError(nameof(Socio.TipoMembresia), "Selecciona un tipo de membresía válido.");
            }

            await ValidarDatosAsync(socio, 0);

            if (!ModelState.IsValid || plan == null)
            {
                CargarPlanes(socio.TipoMembresia);
                return View(socio);
            }

            var hoy = DateTime.Today;
            socio.NombreCompleto = socio.NombreCompleto.Trim();
            socio.Telefono = socio.Telefono.Trim();
            socio.Correo = socio.Correo.Trim();
            socio.ContactoEmergencia = string.IsNullOrWhiteSpace(socio.ContactoEmergencia)
                ? "Sin especificar"
                : socio.ContactoEmergencia.Trim();
            socio.TipoMembresia = plan.Nombre;
            socio.FechaRegistro = hoy;
            socio.FechaVencimiento = hoy.AddMonths(plan.Meses);
            socio.Estado = "Activo";

            _context.Socios.Add(socio);
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"Socio '{socio.NombreCompleto}' registrado con membresía {plan.Nombre} (vence {socio.FechaVencimiento:dd/MM/yyyy}).";
            return RedirectToAction(nameof(Index));
        }

        // UPDATE (datos personales; la membresía se cambia con Renovar)
        public async Task<IActionResult> Edit(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();
            return View(socio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("IdSocio,NombreCompleto,Telefono,Correo,FechaNacimiento,ContactoEmergencia")] Socio socio)
        {
            if (id != socio.IdSocio) return NotFound();

            var socioDb = await _context.Socios.FindAsync(id);
            if (socioDb == null) return NotFound();

            ModelState.Remove(nameof(Socio.ContactoEmergencia));
            await ValidarDatosAsync(socio, id);

            if (!ModelState.IsValid)
            {
                // Se conservan los datos de membresía para mostrarlos en la vista
                socio.TipoMembresia = socioDb.TipoMembresia;
                socio.FechaVencimiento = socioDb.FechaVencimiento;
                socio.FechaRegistro = socioDb.FechaRegistro;
                socio.Estado = socioDb.Estado;
                return View(socio);
            }

            socioDb.NombreCompleto = socio.NombreCompleto.Trim();
            socioDb.Telefono = socio.Telefono.Trim();
            socioDb.Correo = socio.Correo.Trim();
            socioDb.FechaNacimiento = socio.FechaNacimiento;
            socioDb.ContactoEmergencia = string.IsNullOrWhiteSpace(socio.ContactoEmergencia)
                ? "Sin especificar"
                : socio.ContactoEmergencia.Trim();

            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"Los datos de '{socioDb.NombreCompleto}' se actualizaron correctamente.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // RENOVAR membresía (GET: elegir plan / POST: aplicar)
        public async Task<IActionResult> Renovar(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();

            if (socio.EstaDeBaja)
            {
                TempData["MensajeError"] = $"'{socio.NombreCompleto}' está dado de baja. Reactívalo antes de renovar su membresía.";
                return RedirectToAction(nameof(Index));
            }

            return View(socio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renovar(int id, string plan)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();

            if (socio.EstaDeBaja)
            {
                TempData["MensajeError"] = $"'{socio.NombreCompleto}' está dado de baja. Reactívalo antes de renovar su membresía.";
                return RedirectToAction(nameof(Index));
            }

            var planElegido = MembresiaPlanes.Buscar(plan);
            if (planElegido == null)
            {
                ModelState.AddModelError("plan", "Selecciona un plan de membresía.");
                return View(socio);
            }

            socio.FechaVencimiento = MembresiaPlanes.NuevoVencimiento(socio.FechaVencimiento, planElegido);
            socio.TipoMembresia = planElegido.Nombre;
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"Membresía {planElegido.Nombre} renovada para '{socio.NombreCompleto}'. Nuevo vencimiento: {socio.FechaVencimiento:dd/MM/yyyy}.";
            return RedirectToAction(nameof(Index));
        }

        // BAJA LÓGICA: Estado = "Baja", no se borra el registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Baja(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();

            socio.Estado = "Baja";
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"'{socio.NombreCompleto}' fue dado de baja (baja lógica).";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();

            socio.Estado = "Activo";
            await _context.SaveChangesAsync();

            TempData["MensajeExito"] = $"'{socio.NombreCompleto}' fue reactivado.";
            return RedirectToAction(nameof(Index));
        }

        // ---- Auxiliares ----

        private void CargarPlanes(string? seleccionado = null)
        {
            ViewBag.Planes = MembresiaPlanes.Todos
                .Select(p => new SelectListItem
                {
                    Value = p.Nombre,
                    Text = $"{p.Nombre} ({p.Duracion})",
                    Selected = p.Nombre == seleccionado
                })
                .ToList();
        }

        private async Task ValidarDatosAsync(Socio socio, int idActual)
        {
            if (socio.FechaNacimiento.Date > DateTime.Today || socio.FechaNacimiento.Year < 1900)
            {
                ModelState.AddModelError(nameof(Socio.FechaNacimiento), "Escribe una fecha de nacimiento válida.");
            }

            if (!string.IsNullOrWhiteSpace(socio.Telefono) && !Regex.IsMatch(socio.Telefono.Trim(), @"^[0-9+()\-\s]{7,20}$"))
            {
                ModelState.AddModelError(nameof(Socio.Telefono), "El teléfono solo puede llevar números y debe tener al menos 7 dígitos.");
            }

            if (!string.IsNullOrWhiteSpace(socio.Correo))
            {
                string correo = socio.Correo.Trim().ToLower();
                bool repetido = await _context.Socios
                    .AnyAsync(s => s.IdSocio != idActual && s.Correo.ToLower() == correo);
                if (repetido)
                {
                    ModelState.AddModelError(nameof(Socio.Correo), "Ya existe un socio con ese correo.");
                }
            }
        }
    }
}
