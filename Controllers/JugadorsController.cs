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
    [Authorize(Roles = "Administrador, Entrenador")]
    public class JugadorsController : Controller
    {
        private readonly SportlogicContext _context;

        public JugadorsController(SportlogicContext context)
        {
            _context = context;
        }

        // GET: Jugadors
        public async Task<IActionResult> Index()
        {
            var sportlogicContext = _context.Jugadors.Include(j => j.Usuario);
            return View(await sportlogicContext.ToListAsync());
        }

        // GET: Jugadors/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugador = await _context.Jugadors
                .Include(j => j.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jugador == null)
            {
                return NotFound();
            }

            LoadPosicionesSelectList();
            return View(jugador);
        }

        // GET: Jugadors/Create
        public IActionResult Create()
        {
           LoadPosicionesSelectList();
            return View();
        }

        // POST: Jugadors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Administrador, Entrenador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Posicion,Edad,Id,Email,EstadoFisico,EstadoFisicodb,EstadoSalud,Nacionalidad")] Jugador jugador)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jugador);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nombre", jugador.UsuarioId);
            LoadPosicionesSelectList(jugador.Posicion); 
            return View(jugador);
        }

        // GET: Jugadors/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugador = await _context.Jugadors.FindAsync(id);
            if (jugador == null)
            {
                return NotFound();
            }
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nombre", jugador.UsuarioId);
            LoadPosicionesSelectList(jugador.Posicion);
            return View(jugador);
        }

        // POST: Jugadors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Edad,Id,Email,EstadoFisico,EstadoFisicodb,EstadoSalud,Nacionalidad,Nombre,Posicion,UsuarioId")] Jugador jugador)
        {
            if (id != jugador.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jugador);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JugadorExists(jugador.Id))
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
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Nombre", jugador.UsuarioId);
            LoadPosicionesSelectList(jugador.Posicion);
            return View(jugador);
        }

        // GET: Jugadors/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugador = await _context.Jugadors
                .Include(j => j.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jugador == null)
            {
                return NotFound();
            }

            return View(jugador);
        }

        // POST: Jugadors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var jugador = await _context.Jugadors.FindAsync(id);
            if (jugador != null)
            {
                _context.Jugadors.Remove(jugador);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JugadorExists(long id)
        {
            return _context.Jugadors.Any(e => e.Id == id);
        }

        private void LoadPosicionesSelectList(string? selectedPosicion = null)
        {
            var posiciones = new List<string>
            {
                "Portero",
                "Defensa Central",
                "Lateral Derecho",
                "Lateral Izquierdo",
                "Mediocampista Defensivo",
                "Mediocampista Central",
                "Mediocampista Ofensivo",
                "Extremo Derecho",
                "Extremo Izquierdo",
                "Delantero"
            };

            ViewData["PosicionList"] = new SelectList(posiciones, selectedPosicion);
        }
    }
}
