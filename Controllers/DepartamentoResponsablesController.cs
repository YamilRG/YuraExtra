using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Data;
using YuraExtra.Models;

namespace YuraExtra.Controllers
{
    public class DepartamentoResponsablesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartamentoResponsablesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DepartamentoResponsables
        public async Task<IActionResult> Index()
        {
            var responsables = _context.DepartamentoResponsables
                .Include(x => x.Departamento)
                .Include(x => x.Usuario);

            return View(await responsables.ToListAsync());
        }

        // GET: DepartamentoResponsables/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departamentoResponsable = await _context.DepartamentoResponsables
                .Include(d => d.Departamento)
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (departamentoResponsable == null)
            {
                return NotFound();
            }

            return View(departamentoResponsable);
        }

        // GET: DepartamentoResponsables/Create
        public IActionResult Create()
        {
            ViewBag.Departamentos = new SelectList(
                _context.Departamentos,
                "Id",
                "Nombre");

            ViewBag.Usuarios = new SelectList(
                _context.Users,
                "Id",
                "NombreCompleto");

            return View();
        }

        // POST: DepartamentoResponsables/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    DepartamentoResponsable model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departamentos = new SelectList(
                    _context.Departamentos,
                    "Id",
                    "Nombre");

                ViewBag.Usuarios = new SelectList(
                    _context.Users,
                    "Id",
                    "NombreCompleto");

                return View(model);
            }

            _context.Add(model);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: DepartamentoResponsables/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departamentoResponsable = await _context.DepartamentoResponsables.FindAsync(id);
            if (departamentoResponsable == null)
            {
                return NotFound();
            }
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "Id", "Id", departamentoResponsable.DepartamentoId);
            ViewData["UsuarioId"] = new SelectList(_context.Set<ApplicationUser>(), "Id", "Id", departamentoResponsable.UsuarioId);
            return View(departamentoResponsable);
        }

        // POST: DepartamentoResponsables/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DepartamentoId,UsuarioId,TipoResponsable")] DepartamentoResponsable departamentoResponsable)
        {
            if (id != departamentoResponsable.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departamentoResponsable);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartamentoResponsableExists(departamentoResponsable.Id))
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
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos, "Id", "Id", departamentoResponsable.DepartamentoId);
            ViewData["UsuarioId"] = new SelectList(_context.Set<ApplicationUser>(), "Id", "Id", departamentoResponsable.UsuarioId);
            return View(departamentoResponsable);
        }

        // GET: DepartamentoResponsables/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var departamentoResponsable = await _context.DepartamentoResponsables
                .Include(d => d.Departamento)
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (departamentoResponsable == null)
            {
                return NotFound();
            }

            return View(departamentoResponsable);
        }

        // POST: DepartamentoResponsables/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var departamentoResponsable = await _context.DepartamentoResponsables.FindAsync(id);
            if (departamentoResponsable != null)
            {
                _context.DepartamentoResponsables.Remove(departamentoResponsable);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepartamentoResponsableExists(int id)
        {
            return _context.DepartamentoResponsables.Any(e => e.Id == id);
        }
    }
}
