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
    public class ProyectosVendidoesController : Controller
    {
        private readonly ProyectofinalContext _context;

        public ProyectosVendidoesController(ProyectofinalContext context)
        {
            _context = context;
        }

        // GET: ProyectosVendidoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProyectosVendidos.ToListAsync());
        }

        // GET: ProyectosVendidoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosVendido = await _context.ProyectosVendidos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proyectosVendido == null)
            {
                return NotFound();
            }

            return View(proyectosVendido);
        }

        // GET: ProyectosVendidoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProyectosVendidoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreProyecto,Precio,Ubicacion,NombreCliente")] ProyectosVendido proyectosVendido)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proyectosVendido);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(proyectosVendido);
        }

        // GET: ProyectosVendidoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosVendido = await _context.ProyectosVendidos.FindAsync(id);
            if (proyectosVendido == null)
            {
                return NotFound();
            }
            return View(proyectosVendido);
        }

        // POST: ProyectosVendidoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreProyecto,Precio,Ubicacion,NombreCliente")] ProyectosVendido proyectosVendido)
        {
            if (id != proyectosVendido.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proyectosVendido);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProyectosVendidoExists(proyectosVendido.Id))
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
            return View(proyectosVendido);
        }

        // GET: ProyectosVendidoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proyectosVendido = await _context.ProyectosVendidos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proyectosVendido == null)
            {
                return NotFound();
            }

            return View(proyectosVendido);
        }

        // POST: ProyectosVendidoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proyectosVendido = await _context.ProyectosVendidos.FindAsync(id);
            if (proyectosVendido != null)
            {
                _context.ProyectosVendidos.Remove(proyectosVendido);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProyectosVendidoExists(int id)
        {
            return _context.ProyectosVendidos.Any(e => e.Id == id);
        }
    }
}
