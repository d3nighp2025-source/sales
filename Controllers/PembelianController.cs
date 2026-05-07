using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;
using SalesApp.Models.ViewModels;

namespace SalesApp.Controllers
{
    [Authorize]
    public class PembelianController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PembelianController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pembelians = await _context.Pembelians
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.Tanggal)
                .ToListAsync();
            return View(pembelians);
        }

        public async Task<IActionResult> Create()
        {
            var noFaktur = await GenerateNoFaktur();
            ViewBag.Suppliers = new SelectList(await _context.Suppliers.OrderBy(s => s.Nama).ToListAsync(), "Id", "Nama");
            var model = new PembelianViewModel
            {
                Pembelian = new Pembelian { NoFaktur = noFaktur, Tanggal = DateTime.Now }
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] PembelianViewModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pembelian = new Pembelian
                {
                    NoFaktur = model.Pembelian.NoFaktur,
                    Tanggal = model.Pembelian.Tanggal,
                    SupplierId = model.Pembelian.SupplierId,
                    Keterangan = model.Pembelian.Keterangan,
                    TotalAmount = model.Details.Sum(d => d.Subtotal),
                    CreatedAt = DateTime.Now
                };

                _context.Pembelians.Add(pembelian);
                await _context.SaveChangesAsync();

                foreach (var detail in model.Details)
                {
                    var pembelianDetail = new PembelianDetail
                    {
                        PembelianId = pembelian.Id,
                        BarangId = detail.BarangId,
                        Qty = detail.Qty,
                        HargaBeli = detail.HargaBeli,
                        Subtotal = detail.Subtotal
                    };
                    _context.PembelianDetails.Add(pembelianDetail);

                    var barang = await _context.Barangs.FindAsync(detail.BarangId);
                    if (barang != null)
                    {
                        barang.Beli += detail.Qty;
                        barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                        barang.UpdatedAt = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, id = pembelian.Id, message = "Pembelian berhasil disimpan!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var pembelian = await _context.Pembelians
                .Include(p => p.Supplier)
                .Include(p => p.Details)
                    .ThenInclude(d => d.Barang)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pembelian == null) return NotFound();
            return View(pembelian);
        }

        public async Task<IActionResult> Invoice(int id)
        {
            var pembelian = await _context.Pembelians
                .Include(p => p.Supplier)
                .Include(p => p.Details)
                    .ThenInclude(d => d.Barang)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pembelian == null) return NotFound();
            return View(pembelian);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var pembelian = await _context.Pembelians
                    .Include(p => p.Details)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (pembelian == null) return NotFound();

                foreach (var detail in pembelian.Details)
                {
                    var barang = await _context.Barangs.FindAsync(detail.BarangId);
                    if (barang != null)
                    {
                        barang.Beli -= detail.Qty;
                        barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                        barang.UpdatedAt = DateTime.Now;
                    }
                }

                _context.Pembelians.Remove(pembelian);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Pembelian berhasil dihapus!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Gagal menghapus pembelian!";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<string> GenerateNoFaktur()
        {
            var today = DateTime.Now;
            var prefix = $"PO/{today:yyyyMMdd}/";
            var lastFaktur = await _context.Pembelians
                .Where(p => p.NoFaktur.StartsWith(prefix))
                .OrderByDescending(p => p.NoFaktur)
                .Select(p => p.NoFaktur)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (lastFaktur != null)
            {
                var lastSeq = lastFaktur.Split('/').Last();
                if (int.TryParse(lastSeq, out int parsed))
                    sequence = parsed + 1;
            }
            return $"{prefix}{sequence:D4}";
        }
    }
}
