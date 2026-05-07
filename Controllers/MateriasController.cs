using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ColegioSanJose.Data;
using ColegioSanJose.Models;

namespace ColegioSanJose.Controllers;

public class MateriasController : Controller
{
    private readonly ApplicationDbContext _context;

    public MateriasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Materias
    public async Task<IActionResult> Index()
    {
        return View(await _context.Materias.ToListAsync());
    }

    // GET: Materias/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var materia = await _context.Materias
            .Include(m => m.Expedientes)
            .ThenInclude(e => e.Alumno)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (materia == null) return NotFound();
        return View(materia);
    }

    // GET: Materias/Create
    public IActionResult Create() => View();

    // POST: Materias/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Codigo,Descripcion")] Materia materia)
    {
        if (ModelState.IsValid)
        {
            _context.Add(materia);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Materia creada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(materia);
    }

    // GET: Materias/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var materia = await _context.Materias.FindAsync(id);
        if (materia == null) return NotFound();
        return View(materia);
    }

    // POST: Materias/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Codigo,Descripcion")] Materia materia)
    {
        if (id != materia.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(materia);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Materia actualizada correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Materias.Any(e => e.Id == materia.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(materia);
    }

    // GET: Materias/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var materia = await _context.Materias.FirstOrDefaultAsync(m => m.Id == id);
        if (materia == null) return NotFound();
        return View(materia);
    }

    // POST: Materias/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var materia = await _context.Materias.FindAsync(id);
        if (materia != null)
        {
            _context.Materias.Remove(materia);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Materia eliminada correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
