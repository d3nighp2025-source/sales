using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

namespace SalesApp.Controllers
{
    [Authorize]
    public class StockOpnameController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockOpnameController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var opnames = await _context.StockOpnames
                .Include(s => s.Barang)
                .OrderByDescending(s => s.Tanggal)
                .ToListAsync();
            return View(opnames);
        }

        public async Task<IActionResult> Create()
        {
            var noBukti = await GenerateNoBukti();
            return View(new StockOpname { NoBukti = noBukti, Tanggal = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockOpname opname)
        {
            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var barang = await _context.Barangs.FindAsync(opname.BarangId);
                    if (barang != null)
                    {
                        opname.StokSistem = barang.SaldoAkhir;
                        opname.Selisih = opname.StokFisik - opname.StokSistem;
                        opname.CreatedAt = DateTime.Now;

                        _context.StockOpnames.Add(opname);

                        barang.SaldoAkhir = opname.StokFisik;
                        barang.SaldoAwal = opname.StokFisik;
                        barang.Jual = 0;
                        barang.Beli = 0;
                        barang.BadStock = 0;
                        barang.UpdatedAt = DateTime.Now;
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["Success"] = "Stock Opname berhasil disimpan!";
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Gagal menyimpan Stock Opname!";
                }
            }
            return View(opname);
        }

        private async Task<string> GenerateNoBukti()
        {
            var today = DateTime.Now;
            var prefix = $"SO/{today:yyyyMMdd}/";
            var last = await _context.StockOpnames
                .Where(s => s.NoBukti.StartsWith(prefix))
                .OrderByDescending(s => s.NoBukti)
                .Select(s => s.NoBukti)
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
