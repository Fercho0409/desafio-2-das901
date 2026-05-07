using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ColegioSanJose.Data;
using ColegioSanJose.Models;

namespace ColegioSanJose.Controllers;

public class AlumnosController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlumnosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Alumnos
    public async Task<IActionResult> Index()
    {
        return View(await _context.Alumnos.ToListAsync());
    }

    // GET: Alumnos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var alumno = await _context.Alumnos
            .Include(a => a.Expedientes)
            .ThenInclude(e => e.Materia)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (alumno == null) return NotFound();
        return View(alumno);
    }

    // GET: Alumnos/Create
    public IActionResult Create() => View();

    // POST: Alumnos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Apellido,Carne,Correo")] Alumno alumno)
    {
        if (ModelState.IsValid)
        {
            _context.Add(alumno);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Alumno creado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(alumno);
    }

    // GET: Alumnos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno == null) return NotFound();
        return View(alumno);
    }

    // POST: Alumnos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Carne,Correo")] Alumno alumno)
    {
        if (id != alumno.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(alumno);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Alumno actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Alumnos.Any(e => e.Id == alumno.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(alumno);
    }

    // GET: Alumnos/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var alumno = await _context.Alumnos.FirstOrDefaultAsync(m => m.Id == id);
        if (alumno == null) return NotFound();
        return View(alumno);
    }

    // POST: Alumnos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno != null)
        {
            _context.Alumnos.Remove(alumno);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Alumno eliminado correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
