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
    public class ProyectosCompletadoesController : Controller
    {
        private readonly ProyectofinalContext _context;

        public ProyectosCompletadoesController(ProyectofinalContext context)
        {
            _context = context;
        }

        // GET: ProyectosCompletadoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProyectosCompletados.ToListAsync());
        }

        // GET: ProyectosCompletadoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosCompletado = await _context.ProyectosCompletados
                .FirstOrDefaultAsync(m => m.ProyectoId == id);
            if (proyectosCompletado == null)
            {
                return NotFound();
            }

            return View(proyectosCompletado);
        }

        // GET: ProyectosCompletadoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProyectosCompletadoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProyectoId,NombreProyecto,Descripcion,FechaInicio,FechaFin,Estado,CargoResponsable,Responsable")] ProyectosCompletado proyectosCompletado)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proyectosCompletado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(proyectosCompletado);
        }

        // GET: ProyectosCompletadoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosCompletado = await _context.ProyectosCompletados.FindAsync(id);
            if (proyectosCompletado == null)
            {
                return NotFound();
            }
            return View(proyectosCompletado);
        }

        // POST: ProyectosCompletadoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProyectoId,NombreProyecto,Descripcion,FechaInicio,FechaFin,Estado,CargoResponsable,Responsable")] ProyectosCompletado proyectosCompletado)
        {
            if (id != proyectosCompletado.ProyectoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proyectosCompletado);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProyectosCompletadoExists(proyectosCompletado.ProyectoId))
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
            return View(proyectosCompletado);
        }

        // GET: ProyectosCompletadoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosCompletado = await _context.ProyectosCompletados
                .FirstOrDefaultAsync(m => m.ProyectoId == id);
            if (proyectosCompletado == null)
            {
                return NotFound();
            }

            return View(proyectosCompletado);
        }

        // POST: ProyectosCompletadoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyectosCompletado = await _context.ProyectosCompletados.FindAsync(id);
            if (proyectosCompletado != null)
            {
                _context.ProyectosCompletados.Remove(proyectosCompletado);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProyectosCompletadoExists(int id)
        {
            return _context.ProyectosCompletados.Any(e => e.ProyectoId == id);
        }
    }
}
