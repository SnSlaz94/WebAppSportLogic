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
    [Authorize(Roles = "Administrador, Médico")]
    public class RevisionMedicasController : Controller
    {
        private readonly SportlogicContext _context;

        public RevisionMedicasController(SportlogicContext context)
        {
            _context = context;
        }

        // GET: RevisionMedicas
        public async Task<IActionResult> Index()
        {
            var sportlogicContext = _context.RevisionMedicas.Include(r => r.Jugador);
            return View(await sportlogicContext.ToListAsync());
        }

        // GET: RevisionMedicas/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var revisionMedica = await _context.RevisionMedicas
                .Include(r => r.Jugador)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (revisionMedica == null)
            {
                return NotFound();
            }

            return View(revisionMedica);
        }

        // GET: RevisionMedicas/Create
        public IActionResult Create()
        {
            ViewData["JugadorId"] = new SelectList(_context.Jugadors, "Id", "Nombre");
            return View();
        }

        // POST: RevisionMedicas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Fecha,Id,JugadorId,Diagnostico,Observaciones")] RevisionMedica revisionMedica)
        {
            if (ModelState.IsValid)
            {
                _context.Add(revisionMedica);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["JugadorId"] = new SelectList(_context.Jugadors, "Id", "Nombre", revisionMedica.JugadorId);
            return View(revisionMedica);
        }

        // GET: RevisionMedicas/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var revisionMedica = await _context.RevisionMedicas.FindAsync(id);
            if (revisionMedica == null) return NotFound();

            ViewData["JugadorId"] = new SelectList(_context.Jugadors, "Id", "Nombre", revisionMedica.JugadorId);
            return View(revisionMedica);
        }

        // POST: RevisionMedicas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Fecha,Id,JugadorId,Diagnostico,EstadoSalud,Observaciones")] RevisionMedica revisionMedica)
        {
            if (id != revisionMedica.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(revisionMedica);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RevisionMedicaExists(revisionMedica.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["JugadorId"] = new SelectList(_context.Jugadors, "Id", "Nombre", revisionMedica.JugadorId);
            return View(revisionMedica);
        }

        // GET: RevisionMedicas/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var revisionMedica = await _context.RevisionMedicas
                .Include(r => r.Jugador)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (revisionMedica == null)
            {
                return NotFound();
            }

            return View(revisionMedica);
        }

        // POST: RevisionMedicas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var revisionMedica = await _context.RevisionMedicas.FindAsync(id);
            if (revisionMedica != null)
            {
                _context.RevisionMedicas.Remove(revisionMedica);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RevisionMedicaExists(long id)
        {
            return _context.RevisionMedicas.Any(e => e.Id == id);
        }
    }
}
