using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ColegioSanJose.Data;
using ColegioSanJose.Models;

namespace ColegioSanJose.Controllers;

public class ExpedientesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExpedientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Expedientes
    public async Task<IActionResult> Index(string? buscarAlumno, int? materiaId)
    {
        var query = _context.Expedientes
            .Include(e => e.Alumno)
            .Include(e => e.Materia)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscarAlumno))
        {
            var search = buscarAlumno.ToLower();
            query = query.Where(e =>
                e.Alumno!.Nombre.ToLower().Contains(search) ||
                e.Alumno!.Apellido.ToLower().Contains(search));
        }

        if (materiaId.HasValue && materiaId > 0)
        {
            query = query.Where(e => e.MateriaId == materiaId);
        }

        ViewBag.BuscarAlumno = buscarAlumno;
        ViewBag.MateriaId = materiaId;
        ViewBag.Materias = new SelectList(await _context.Materias.ToListAsync(), "Id", "Nombre", materiaId);

        return View(await query.OrderBy(e => e.Alumno!.Apellido).ToListAsync());
    }

    // GET: Expedientes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var expediente = await _context.Expedientes
            .Include(e => e.Alumno)
            .Include(e => e.Materia)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (expediente == null) return NotFound();
        return View(expediente);
    }

    // GET: Expedientes/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.AlumnoId = new SelectList(await _context.Alumnos.ToListAsync(), "Id", "NombreCompleto");
        ViewBag.MateriaId = new SelectList(await _context.Materias.ToListAsync(), "Id", "Nombre");
        return View();
    }

    // POST: Expedientes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AlumnoId,MateriaId,NotaFinal,Observaciones")] Expediente expediente)
    {
        if (ModelState.IsValid)
        {
            expediente.FechaRegistro = DateTime.Now;
            _context.Add(expediente);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Expediente creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.AlumnoId = new SelectList(await _context.Alumnos.ToListAsync(), "Id", "NombreCompleto", expediente.AlumnoId);
        ViewBag.MateriaId = new SelectList(await _context.Materias.ToListAsync(), "Id", "Nombre", expediente.MateriaId);
        return View(expediente);
    }

    // GET: Expedientes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var expediente = await _context.Expedientes.FindAsync(id);
        if (expediente == null) return NotFound();

        ViewBag.AlumnoId = new SelectList(await _context.Alumnos.ToListAsync(), "Id", "NombreCompleto", expediente.AlumnoId);
        ViewBag.MateriaId = new SelectList(await _context.Materias.ToListAsync(), "Id", "Nombre", expediente.MateriaId);
        return View(expediente);
    }

    // POST: Expedientes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,AlumnoId,MateriaId,NotaFinal,Observaciones,FechaRegistro")] Expediente expediente)
    {
        if (id != expediente.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(expediente);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Expediente actualizado correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Expedientes.Any(e => e.Id == expediente.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewBag.AlumnoId = new SelectList(await _context.Alumnos.ToListAsync(), "Id", "NombreCompleto", expediente.AlumnoId);
        ViewBag.MateriaId = new SelectList(await _context.Materias.ToListAsync(), "Id", "Nombre", expediente.MateriaId);
        return View(expediente);
    }

    // GET: Expedientes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var expediente = await _context.Expedientes
            .Include(e => e.Alumno)
            .Include(e => e.Materia)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (expediente == null) return NotFound();
        return View(expediente);
    }

    // POST: Expedientes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var expediente = await _context.Expedientes.FindAsync(id);
        if (expediente != null)
        {
            _context.Expedientes.Remove(expediente);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Expediente eliminado correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
