using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal_Inmoviliario.Data;
using Portal_Inmoviliario.Models;

namespace Portal_Inmoviliario.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PAGE_SIZE = 5;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string ciudad, TipoInmueble? tipo, 
            decimal? precioMin, decimal? precioMax, int? dormitorios, int pagina = 1)
        {
            // Validaciones server-side
            if (precioMin.HasValue && precioMin < 0)
                ModelState.AddModelError("PrecioMin", "El precio mínimo no puede ser negativo");
            
            if (precioMax.HasValue && precioMax < 0)
                ModelState.AddModelError("PrecioMax", "El precio máximo no puede ser negativo");
            
            if (precioMin.HasValue && precioMax.HasValue && precioMin > precioMax)
                ModelState.AddModelError("", "El precio mínimo no puede ser mayor al máximo");
            
            if (dormitorios.HasValue && dormitorios < 0)
                ModelState.AddModelError("Dormitorios", "Los dormitorios no pueden ser negativos");

            var query = _context.Inmuebles.Where(i => i.Activo);

            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(ciudad))
                    query = query.Where(i => i.Ciudad.Contains(ciudad));
                
                if (tipo.HasValue)
                    query = query.Where(i => i.Tipo == tipo.Value);
                
                if (precioMin.HasValue)
                    query = query.Where(i => i.Precio >= precioMin.Value);
                
                if (precioMax.HasValue)
                    query = query.Where(i => i.Precio <= precioMax.Value);
                
                if (dormitorios.HasValue)
                    query = query.Where(i => i.Dormitorios >= dormitorios.Value);
            }

            var totalInmuebles = await query.CountAsync();
            var inmuebles = await query
                .Skip((pagina - 1) * PAGE_SIZE)
                .Take(PAGE_SIZE)
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(totalInmuebles / (double)PAGE_SIZE);
            ViewBag.CiudadFiltro = ciudad;
            ViewBag.TipoFiltro = tipo;
            ViewBag.PrecioMinFiltro = precioMin;
            ViewBag.PrecioMaxFiltro = precioMax;
            ViewBag.DormitoriosFiltro = dormitorios;

            return View(inmuebles);
        }

        public async Task<IActionResult> Detalle(int id)
{
    var inmueble = await _context.Inmuebles.FindAsync(id);
    if (inmueble == null || !inmueble.Activo)
        return NotFound();

    // Verificar si tiene reserva activa
    var tieneReservaActiva = await _context.Reservas
        .AnyAsync(r => r.InmuebleId == id && r.FechaExpiracion > DateTime.Now);
    
    ViewBag.TieneReservaActiva = tieneReservaActiva;

    return View(inmueble);
}

        public IActionResult Privacy()
        {
            return View();
        }
    }
}