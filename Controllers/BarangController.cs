using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

namespace SalesApp.Controllers
{
    [Authorize]
    public class BarangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BarangController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var barangs = await _context.Barangs.Include(b => b.Kategori).OrderBy(b => b.Nama).ToListAsync();
            return View(barangs);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Kategoris = new SelectList(await _context.Kategoris.ToListAsync(), "Id", "Nama");
            return View(new Barang());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Barang barang)
        {
            if (ModelState.IsValid)
            {
                barang.SaldoAkhir = barang.SaldoAwal;
                barang.CreatedAt = DateTime.Now;
                _context.Barangs.Add(barang);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Barang berhasil ditambahkan!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Kategoris = new SelectList(await _context.Kategoris.ToListAsync(), "Id", "Nama", barang.KategoriId);
            return View(barang);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var barang = await _context.Barangs.FindAsync(id);
            if (barang == null) return NotFound();
            ViewBag.Kategoris = new SelectList(await _context.Kategoris.ToListAsync(), "Id", "Nama", barang.KategoriId);
            return View(barang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Barang barang)
        {
            if (id != barang.Id) return NotFound();
            if (ModelState.IsValid)
            {
                barang.UpdatedAt = DateTime.Now;
                _context.Update(barang);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Barang berhasil diupdate!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Kategoris = new SelectList(await _context.Kategoris.ToListAsync(), "Id", "Nama", barang.KategoriId);
            return View(barang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var barang = await _context.Barangs.FindAsync(id);
            if (barang == null) return NotFound();
            _context.Barangs.Remove(barang);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Barang berhasil dihapus!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var items = await _context.Barangs
                .Where(b => b.Nama.Contains(term) || b.Kode.Contains(term) || (b.Barcode != null && b.Barcode.Contains(term)))
                .Select(b => new
                {
                    id = b.Id,
                    kode = b.Kode,
                    nama = b.Nama,
                    barcode = b.Barcode,
                    hargaBeli = b.HargaBeli,
                    hargaJual = b.HargaJual,
                    saldoAkhir = b.SaldoAkhir,
                    satuan = b.Satuan
                })
                .Take(20)
                .ToListAsync();
            return Json(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var item = await _context.Barangs
                .Where(b => b.Barcode == barcode)
                .Select(b => new
                {
                    id = b.Id,
                    kode = b.Kode,
                    nama = b.Nama,
                    barcode = b.Barcode,
                    hargaBeli = b.HargaBeli,
                    hargaJual = b.HargaJual,
                    saldoAkhir = b.SaldoAkhir,
                    satuan = b.Satuan
                })
                .FirstOrDefaultAsync();
            if (item == null) return NotFound();
            return Json(item);
        }
    }
}
