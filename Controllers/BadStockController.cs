using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

namespace SalesApp.Controllers
{
    [Authorize]
    public class BadStockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BadStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var badStocks = await _context.BadStocks
                .Include(b => b.Barang)
                .OrderByDescending(b => b.Tanggal)
                .ToListAsync();
            return View(badStocks);
        }

        public async Task<IActionResult> Create()
        {
            var noBukti = await GenerateNoBukti();
            ViewBag.NoBukti = noBukti;
            return View(new BadStockTransaction { NoBukti = noBukti, Tanggal = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BadStockTransaction badStock)
        {
            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    badStock.CreatedAt = DateTime.Now;
                    _context.BadStocks.Add(badStock);

                    var barang = await _context.Barangs.FindAsync(badStock.BarangId);
                    if (barang != null)
                    {
                        barang.BadStock += badStock.Qty;
                        barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                        barang.UpdatedAt = DateTime.Now;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["Success"] = "Bad Stock berhasil ditambahkan!";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Gagal menyimpan Bad Stock!";
                }
            }
            return View(badStock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var badStock = await _context.BadStocks.FindAsync(id);
                if (badStock == null) return NotFound();

                var barang = await _context.Barangs.FindAsync(badStock.BarangId);
                if (barang != null)
                {
                    barang.BadStock -= badStock.Qty;
                    barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                    barang.UpdatedAt = DateTime.Now;
                }

                _context.BadStocks.Remove(badStock);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Bad Stock berhasil dihapus!";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Gagal menghapus Bad Stock!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> GenerateNoBukti()
        {
            var today = DateTime.Now;
            var prefix = $"BS/{today:yyyyMMdd}/";
            var last = await _context.BadStocks
                .Where(b => b.NoBukti.StartsWith(prefix))
                .OrderByDescending(b => b.NoBukti)
                .Select(b => b.NoBukti)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (last != null)
            {
                var lastSeq = last.Split('/').Last();
                if (int.TryParse(lastSeq, out int parsed))
                    sequence = parsed + 1;
            }
            return $"{prefix}{sequence:D4}";
        }
    }
}
