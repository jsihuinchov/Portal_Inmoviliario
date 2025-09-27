using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal_Inmoviliario.Data;
using Portal_Inmoviliario.Models;

using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDistributedCache _cache;
    private const int PAGE_SIZE = 5;

    public HomeController(ApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<IActionResult> Index(string ciudad, TipoInmueble? tipo, 
    decimal? precioMin, decimal? precioMax, int? dormitorios, int pagina = 1)
{
    // Solo sesión por ahora (sin cache)
    HttpContext.Session.SetString("UltimaCiudad", ciudad ?? "");
    HttpContext.Session.SetInt32("UltimoInmuebleId", 0);

    var query = _context.Inmuebles.Where(i => i.Activo);

    if (!string.IsNullOrEmpty(ciudad))
        query = query.Where(i => i.Ciudad.Contains(ciudad));
    
    if (tipo.HasValue)
        query = query.Where(i => i.Tipo == tipo.Value);

    var inmueblesList = await query
        .OrderBy(i => i.Id)
        .Skip((pagina - 1) * PAGE_SIZE)
        .Take(PAGE_SIZE)
        .ToListAsync();

    ViewBag.PaginaActual = pagina;
    return View(inmueblesList);
}
}