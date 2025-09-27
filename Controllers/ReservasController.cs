using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal_Inmoviliario.Data;
using Portal_Inmoviliario.Models;
using System.Security.Claims;

namespace Portal_Inmoviliario.Controllers
{
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var inmueble = await _context.Inmuebles.FindAsync(inmuebleId);
            
            if (inmueble == null) return NotFound();

            var reservaActiva = await _context.Reservas
                .AnyAsync(r => r.InmuebleId == inmuebleId && 
                              r.FechaExpiracion > DateTime.Now);

            if (reservaActiva)
            {
                TempData["Error"] = "El inmueble ya tiene una reserva activa";
                return RedirectToAction("Detalle", "Home", new { id = inmuebleId });
            }

            var reserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = userId,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inmueble reservado por 48 horas exitosamente";
            return RedirectToAction("Detalle", "Home", new { id = inmuebleId });
        }
    }
}