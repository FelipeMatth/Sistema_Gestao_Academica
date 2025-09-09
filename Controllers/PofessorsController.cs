using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebLPBCC.Models;

namespace WebLPBCC.Controllers
{
    public class PofessorsController : Controller
    {
        private readonly Contexto _context;

        public PofessorsController(Contexto context)
        {
            _context = context;
        }

        // GET: Pofessors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Pofessores.ToListAsync());
        }

        // GET: Pofessors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pofessor = await _context.Pofessores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pofessor == null)
            {
                return NotFound();
            }

            return View(pofessor);
        }

        // GET: Pofessors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pofessors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Especialidade")] Pofessor pofessor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pofessor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pofessor);
        }

        // GET: Pofessors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pofessor = await _context.Pofessores.FindAsync(id);
            if (pofessor == null)
            {
                return NotFound();
            }
            return View(pofessor);
        }

        // POST: Pofessors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Especialidade")] Pofessor pofessor)
        {
            if (id != pofessor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pofessor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PofessorExists(pofessor.Id))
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
            return View(pofessor);
        }

        // GET: Pofessors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pofessor = await _context.Pofessores
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pofessor == null)
            {
                return NotFound();
            }

            return View(pofessor);
        }

        // POST: Pofessors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pofessor = await _context.Pofessores.FindAsync(id);
            if (pofessor != null)
            {
                _context.Pofessores.Remove(pofessor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PofessorExists(int id)
        {
            return _context.Pofessores.Any(e => e.Id == id);
        }
    }
}
