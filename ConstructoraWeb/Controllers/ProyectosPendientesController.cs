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
    public class ProyectosPendientesController : Controller
    {
        private readonly ProyectofinalContext _context;

        public ProyectosPendientesController(ProyectofinalContext context)
        {
            _context = context;
        }

        // GET: ProyectosPendientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProyectosPendientes.ToListAsync());
        }

        // GET: ProyectosPendientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosPendiente = await _context.ProyectosPendientes
                .FirstOrDefaultAsync(m => m.ProyectoId == id);
            if (proyectosPendiente == null)
            {
                return NotFound();
            }

            return View(proyectosPendiente);
        }

        // GET: ProyectosPendientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProyectosPendientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProyectoId,NombreProyecto,Descripcion,FechaInicio,FechaFin,Estado,CargoResponsable,Responsable")] ProyectosPendiente proyectosPendiente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proyectosPendiente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(proyectosPendiente);
        }

        // GET: ProyectosPendientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosPendiente = await _context.ProyectosPendientes.FindAsync(id);
            if (proyectosPendiente == null)
            {
                return NotFound();
            }
            return View(proyectosPendiente);
        }

        // POST: ProyectosPendientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProyectoId,NombreProyecto,Descripcion,FechaInicio,FechaFin,Estado,CargoResponsable,Responsable")] ProyectosPendiente proyectosPendiente)
        {
            if (id != proyectosPendiente.ProyectoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proyectosPendiente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProyectosPendienteExists(proyectosPendiente.ProyectoId))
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
            return View(proyectosPendiente);
        }

        // GET: ProyectosPendientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosPendiente = await _context.ProyectosPendientes
                .FirstOrDefaultAsync(m => m.ProyectoId == id);
            if (proyectosPendiente == null)
            {
                return NotFound();
            }

            return View(proyectosPendiente);
        }

        // POST: ProyectosPendientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyectosPendiente = await _context.ProyectosPendientes.FindAsync(id);
            if (proyectosPendiente != null)
            {
                _context.ProyectosPendientes.Remove(proyectosPendiente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProyectosPendienteExists(int id)
        {
            return _context.ProyectosPendientes.Any(e => e.ProyectoId == id);
        }

        

    }
}
