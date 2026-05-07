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
    public class PenjualanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PenjualanController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var penjualans = await _context.Penjualans
                .Include(p => p.Customer)
                .OrderByDescending(p => p.Tanggal)
                .ToListAsync();
            return View(penjualans);
        }

        public async Task<IActionResult> Create()
        {
            var noFaktur = await GenerateNoFaktur();
            ViewBag.Customers = new SelectList(await _context.Customers.OrderBy(c => c.Nama).ToListAsync(), "Id", "Nama");
            var model = new PenjualanViewModel
            {
                Penjualan = new Penjualan { NoFaktur = noFaktur, Tanggal = DateTime.Now }
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] PenjualanViewModel model)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var penjualan = new Penjualan
                {
                    NoFaktur = model.Penjualan.NoFaktur,
                    Tanggal = model.Penjualan.Tanggal,
                    CustomerId = model.Penjualan.CustomerId,
                    Keterangan = model.Penjualan.Keterangan,
                    TotalAmount = model.Details.Sum(d => d.Subtotal),
                    CreatedAt = DateTime.Now
                };

                _context.Penjualans.Add(penjualan);
                await _context.SaveChangesAsync();

                foreach (var detail in model.Details)
                {
                    var penjualanDetail = new PenjualanDetail
                    {
                        PenjualanId = penjualan.Id,
                        BarangId = detail.BarangId,
                        Qty = detail.Qty,
                        HargaJual = detail.HargaJual,
                        Subtotal = detail.Subtotal
                    };
                    _context.PenjualanDetails.Add(penjualanDetail);

                    var barang = await _context.Barangs.FindAsync(detail.BarangId);
                    if (barang != null)
                    {
                        barang.Jual += detail.Qty;
                        barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                        barang.UpdatedAt = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, id = penjualan.Id, message = "Penjualan berhasil disimpan!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var penjualan = await _context.Penjualans
                .Include(p => p.Customer)
                .Include(p => p.Details)
                    .ThenInclude(d => d.Barang)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (penjualan == null) return NotFound();
            return View(penjualan);
        }

        public async Task<IActionResult> Invoice(int id)
        {
            var penjualan = await _context.Penjualans
                .Include(p => p.Customer)
                .Include(p => p.Details)
                    .ThenInclude(d => d.Barang)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (penjualan == null) return NotFound();
            return View(penjualan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var penjualan = await _context.Penjualans
                    .Include(p => p.Details)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (penjualan == null) return NotFound();

                foreach (var detail in penjualan.Details)
                {
                    var barang = await _context.Barangs.FindAsync(detail.BarangId);
                    if (barang != null)
                    {
                        barang.Jual -= detail.Qty;
                        barang.SaldoAkhir = barang.SaldoAwal + barang.Beli - barang.Jual - barang.BadStock;
                        barang.UpdatedAt = DateTime.Now;
                    }
                }

                _context.Penjualans.Remove(penjualan);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Penjualan berhasil dihapus!";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Gagal menghapus penjualan!";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<string> GenerateNoFaktur()
        {
            var today = DateTime.Now;
            var prefix = $"INV/{today:yyyyMMdd}/";
            var lastFaktur = await _context.Penjualans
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
