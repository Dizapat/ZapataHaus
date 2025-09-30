using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ConstructoraWeb.Models;

namespace ConstructoraWeb.Controllers
{
    public class ProyectosEnCursoesController : Controller
    {
        private readonly ProyectofinalContext _context;

        public ProyectosEnCursoesController(ProyectofinalContext context)
        {
            _context = context;
        }

        // GET: ProyectosEnCursoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProyectosEnCursos.ToListAsync());
        }

        // GET: ProyectosEnCursoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosEnCurso = await _context.ProyectosEnCursos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proyectosEnCurso == null)
            {
                return NotFound();
            }

            return View(proyectosEnCurso);
        }

        // GET: ProyectosEnCursoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProyectosEnCursoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,FechaInicio,Responsable")] ProyectosEnCurso proyectosEnCurso)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proyectosEnCurso);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(proyectosEnCurso);
        }

        // GET: ProyectosEnCursoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosEnCurso = await _context.ProyectosEnCursos.FindAsync(id);
            if (proyectosEnCurso == null)
            {
                return NotFound();
            }
            return View(proyectosEnCurso);
        }

        // POST: ProyectosEnCursoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,FechaInicio,Responsable")] ProyectosEnCurso proyectosEnCurso)
        {
            if (id != proyectosEnCurso.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proyectosEnCurso);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProyectosEnCursoExists(proyectosEnCurso.Id))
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
            return View(proyectosEnCurso);
        }

        // GET: ProyectosEnCursoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosEnCurso = await _context.ProyectosEnCursos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proyectosEnCurso == null)
            {
                return NotFound();
            }

            return View(proyectosEnCurso);
        }

        // POST: ProyectosEnCursoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyectosEnCurso = await _context.ProyectosEnCursos.FindAsync(id);
            if (proyectosEnCurso != null)
            {
                _context.ProyectosEnCursos.Remove(proyectosEnCurso);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProyectosEnCursoExists(int id)
        {
            return _context.ProyectosEnCursos.Any(e => e.Id == id);
        }
    }
}
