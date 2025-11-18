using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestaoDocumentos.Data;
using GestaoDocumentos.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestaoDocumentos.Controllers
{

    public class TerceiroSetorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerceiroSetorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TerceiroSetor
        [Authorize(Roles = "Admin, Terceiro")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.TerceiroSetor.ToListAsync());
        }

        // GET: TerceiroSetor/Details/5
        [Authorize(Roles = "Admin, Terceiro")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetor
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: TerceiroSetor/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,PlanoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiroSetor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetor.FindAsync(id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }
            return View(terceiroSetor);
        }

        // POST: TerceiroSetor/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PlanoSocial,CNPJ,Entidade")] TerceiroSetor terceiroSetor)
        {
            if (id != terceiroSetor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terceiroSetor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerceiroSetorExists(terceiroSetor.Id))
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
            return View(terceiroSetor);
        }

        // GET: TerceiroSetor/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiroSetor = await _context.TerceiroSetor
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiroSetor == null)
            {
                return NotFound();
            }

            return View(terceiroSetor);
        }

        // POST: TerceiroSetor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terceiroSetor = await _context.TerceiroSetor.FindAsync(id);
            if (terceiroSetor != null)
            {
                _context.TerceiroSetor.Remove(terceiroSetor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TerceiroSetorExists(int id)
        {
            return _context.TerceiroSetor.Any(e => e.Id == id);
        }
    }
}
