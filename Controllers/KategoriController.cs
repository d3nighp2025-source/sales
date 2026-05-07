using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

namespace SalesApp.Controllers
{
    [Authorize]
    public class KategoriController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KategoriController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Kategoris.OrderBy(k => k.Nama).ToListAsync());
        }

        public IActionResult Create() => View(new Kategori());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategori kategori)
        {
            if (ModelState.IsValid)
            {
                _context.Kategoris.Add(kategori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kategori berhasil ditambahkan!";
                return RedirectToAction(nameof(Index));
            }
            return View(kategori);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var kategori = await _context.Kategoris.FindAsync(id);
            if (kategori == null) return NotFound();
            return View(kategori);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategori kategori)
        {
            if (id != kategori.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(kategori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kategori berhasil diupdate!";
                return RedirectToAction(nameof(Index));
            }
            return View(kategori);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _context.Kategoris.FindAsync(id);
            if (kategori == null) return NotFound();
            _context.Kategoris.Remove(kategori);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Kategori berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }
    }
}
