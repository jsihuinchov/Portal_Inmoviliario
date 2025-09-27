using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal_Inmoviliario.Data;
using Portal_Inmoviliario.Models;
using System.Security.Claims;

namespace Portal_Inmoviliario.Controllers
{
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // AGENDAR VISITA - GET
        public IActionResult AgendarVisita(int inmuebleId)
        {
            var inmueble = _context.Inmuebles.Find(inmuebleId);
            if (inmueble == null) return NotFound();

            ViewBag.Inmueble = inmueble;
            return View();
        }

        // AGENDAR VISITA - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgendarVisita(int inmuebleId, DateTime fechaInicio, DateTime fechaFin, string notas)
        {
            if (!User.Identity.IsAuthenticated)
            {
                ModelState.AddModelError("", "Debe iniciar sesión para agendar visitas");
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            
            if (inmueble == null) return NotFound();

            // Validar horario laboral (08:00 - 19:00)
            if (fechaInicio.TimeOfDay < TimeSpan.FromHours(8) || fechaFin.TimeOfDay > TimeSpan.FromHours(19))
            {
                ModelState.AddModelError("", "Las visitas solo pueden agendarse entre 8:00 AM y 7:00 PM");
            }

            if (fechaInicio >= fechaFin)
            {
                ModelState.AddModelError("", "La fecha de inicio debe ser anterior a la fecha de fin");
            }

            // Validar que no hay visitas solapadas
            var visitaSolapada = await _context.Visitas
                .AnyAsync(v => v.InmuebleId == inmuebleId && 
                              v.Estado != EstadoVisita.Cancelada &&
                              v.FechaInicio < fechaFin && 
                              v.FechaFin > fechaInicio);

            if (visitaSolapada)
            {
                ModelState.AddModelError("", "Ya existe una visita agendada para ese horario");
            }

            if (ModelState.IsValid)
            {
                var visita = new Visita
                {
                    InmuebleId = inmuebleId,
                    UsuarioId = userId,
                    FechaInicio = fechaInicio,
                    FechaFin = fechaFin,
                    Notas = notas,
                    Estado = EstadoVisita.Solicitada
                };

                _context.Visitas.Add(visita);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Visita agendada exitosamente";
                return RedirectToAction("Detalle", "Home", new { id = inmuebleId });
            }

            ViewBag.Inmueble = inmueble;
            return View();
        }
    }
}