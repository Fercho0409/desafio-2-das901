using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ColegioSanJose.Data;
using ColegioSanJose.Models;

namespace ColegioSanJose.Controllers;

public class EstadisticasController : Controller
{
    private readonly ApplicationDbContext _context;

    public EstadisticasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Estadisticas/Promedios
    public async Task<IActionResult> Promedios()
    {
        var promedios = await _context.Expedientes
            .Include(e => e.Alumno)
            .GroupBy(e => new { e.AlumnoId, e.Alumno!.Nombre, e.Alumno.Apellido, e.Alumno.Carne })
            .Select(g => new PromedioAlumnoViewModel
            {
                NombreCompleto = g.Key.Nombre + " " + g.Key.Apellido,
                Carne = g.Key.Carne,
                Promedio = Math.Round(g.Average(e => e.NotaFinal), 2),
                TotalMaterias = g.Count()
            })
            .OrderByDescending(p => p.Promedio)
            .ToListAsync();

        return View(promedios);
    }
}
