using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tallandia.Data;
using Tallandia.Models;

namespace Tallandia.Controllers
{
    public class LesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Les
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Lessen.Include(l => l.Auto).Include(l => l.Leerling).Include(l => l.Leraar);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Les/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var les = await _context.Lessen
                .Include(l => l.Auto)
                .Include(l => l.Leerling)
                .Include(l => l.Leraar)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (les == null)
            {
                return NotFound();
            }

            return View(les);
        }

        // GET: Les/Create
        public IActionResult Create()
        {
            ViewData["AutoId"] = new SelectList(_context.Autos, "Id", "Id");
            ViewData["LeerlingId"] = new SelectList(_context.Leerlingen, "Id", "Id");
            ViewData["LeraarId"] = new SelectList(_context.Leraren, "Id", "Id");
            return View();
        }

        // POST: Les/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Datum,Tijd,LeerlingId,LeraarId,AutoId")] Les les)
        {
            if (ModelState.IsValid)
            {
                _context.Add(les);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AutoId"] = new SelectList(_context.Autos, "Id", "Id", les.AutoId);
            ViewData["LeerlingId"] = new SelectList(_context.Leerlingen, "Id", "Id", les.LeerlingId);
            ViewData["LeraarId"] = new SelectList(_context.Leraren, "Id", "Id", les.LeraarId);
            return View(les);
        }

        // GET: Les/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var les = await _context.Lessen.FindAsync(id);
            if (les == null)
            {
                return NotFound();
            }
            ViewData["AutoId"] = new SelectList(_context.Autos, "Id", "Id", les.AutoId);
            ViewData["LeerlingId"] = new SelectList(_context.Leerlingen, "Id", "Id", les.LeerlingId);
            ViewData["LeraarId"] = new SelectList(_context.Leraren, "Id", "Id", les.LeraarId);
            return View(les);
        }

        // POST: Les/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Datum,Tijd,LeerlingId,LeraarId,AutoId")] Les les)
        {
            if (id != les.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(les);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LesExists(les.Id))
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
            ViewData["AutoId"] = new SelectList(_context.Autos, "Id", "Id", les.AutoId);
            ViewData["LeerlingId"] = new SelectList(_context.Leerlingen, "Id", "Id", les.LeerlingId);
            ViewData["LeraarId"] = new SelectList(_context.Leraren, "Id", "Id", les.LeraarId);
            return View(les);
        }

        // GET: Les/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var les = await _context.Lessen
                .Include(l => l.Auto)
                .Include(l => l.Leerling)
                .Include(l => l.Leraar)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (les == null)
            {
                return NotFound();
            }

            return View(les);
        }

        // POST: Les/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var les = await _context.Lessen.FindAsync(id);
            if (les != null)
            {
                _context.Lessen.Remove(les);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LesExists(int id)
        {
            return _context.Lessen.Any(e => e.Id == id);
        }
    }
}
