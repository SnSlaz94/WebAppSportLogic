using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAppSportLogic.Models;

namespace WebAppSportLogic.Controllers
{
    [Authorize(Roles = "Administrador, Jugador, Entrenador")]
    public class EntrenamientosController : Controller
    {
        private readonly SportlogicContext _context;

        public EntrenamientosController(SportlogicContext context)
        {
            _context = context;
        }

        // GET: Entrenamientoes
        public async Task<IActionResult> Index()
        {
            var sportlogicContext = _context.Entrenamientos;
            return View(await sportlogicContext.ToListAsync());
        }

        // GET: Entrenamientoes/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();
            
            var entrenamiento = await _context.Entrenamientos
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (entrenamiento == null) return NotFound();
            
            return View(entrenamiento);
        }

        // GET: Entrenamientoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Entrenamientoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaHora,Descripcion,Lugar,Titulo")] Entrenamiento entrenamiento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(entrenamiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(entrenamiento);
        }

        // GET: Entrenamientoes/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var entrenamiento = await _context.Entrenamientos.FindAsync(id);
            if (entrenamiento == null) return NotFound();

            return View(entrenamiento);
        }

        // POST: Entrenamientoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,FechaHora,Descripcion,Lugar,Titulo")] Entrenamiento entrenamiento)
        {
            if (id != entrenamiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(entrenamiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EntrenamientoExists(entrenamiento.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            return View(entrenamiento);
        }

        // GET: Entrenamientoes/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var entrenamiento = await _context.Entrenamientos
                .Include(e => e.jugador)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (entrenamiento == null) return NotFound();

            return View(entrenamiento);
        }

        // POST: Entrenamientoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var entrenamiento = await _context.Entrenamientos.FindAsync(id);
            if (entrenamiento != null)
            {
                _context.Entrenamientos.Remove(entrenamiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EntrenamientoExists(long id)
        {
            return _context.Entrenamientos.Any(e => e.Id == id);
        }

        private void LoadTipoEntrenamientoSelectList(string? selectedTipo = null)
        {
            var tipos = new List<string>
            {
                "Físico",
                "Técnico",
                "Táctico",
                "Específico",
                "Recuperación"
            };

            ViewData["TipoEntrenamientoList"] = new SelectList(tipos, selectedTipo);
        }
    }
}
