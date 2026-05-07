using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models.ViewModels;

namespace SalesApp.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> StockPosition()
        {
            var data = await _context.Barangs
                .OrderBy(b => b.Nama)
                .Select(b => new StockPositionViewModel
                {
                    BarangId = b.Id,
                    KodeBarang = b.Kode,
                    NamaBarang = b.Nama,
                    Satuan = b.Satuan,
                    SaldoAwal = b.SaldoAwal,
                    Beli = b.Beli,
                    Jual = b.Jual,
                    BadStock = b.BadStock,
                    SaldoAkhir = b.SaldoAkhir,
                    HargaBeli = b.HargaBeli,
                    HargaJual = b.HargaJual,
                    NilaiBeli = b.SaldoAkhir * b.HargaBeli,
                    NilaiJual = b.SaldoAkhir * b.HargaJual
                })
                .ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> StockMovement(DateTime? startDate, DateTime? endDate, int? barangId)
        {
            startDate ??= DateTime.Now.AddMonths(-1);
            endDate ??= DateTime.Now;

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            ViewBag.BarangId = barangId;

            var movements = new List<StockMovementViewModel>();

            var salesQuery = _context.PenjualanDetails
                .Include(d => d.Penjualan)
                .Include(d => d.Barang)
                .Where(d => d.Penjualan!.Tanggal >= startDate && d.Penjualan.Tanggal <= endDate);

            if (barangId.HasValue)
                salesQuery = salesQuery.Where(d => d.BarangId == barangId.Value);

            var sales = await salesQuery.Select(d => new StockMovementViewModel
            {
                Tanggal = d.Penjualan!.Tanggal,
                NoReferensi = d.Penjualan.NoFaktur,
                TipeTransaksi = "Penjualan",
                NamaBarang = d.Barang!.Nama,
                KodeBarang = d.Barang.Kode,
                QtyMasuk = 0,
                QtyKeluar = d.Qty
            }).ToListAsync();

            var purchaseQuery = _context.PembelianDetails
                .Include(d => d.Pembelian)
                .Include(d => d.Barang)
                .Where(d => d.Pembelian!.Tanggal >= startDate && d.Pembelian.Tanggal <= endDate);

            if (barangId.HasValue)
                purchaseQuery = purchaseQuery.Where(d => d.BarangId == barangId.Value);

            var purchases = await purchaseQuery.Select(d => new StockMovementViewModel
            {
                Tanggal = d.Pembelian!.Tanggal,
                NoReferensi = d.Pembelian.NoFaktur,
                TipeTransaksi = "Pembelian",
                NamaBarang = d.Barang!.Nama,
                KodeBarang = d.Barang.Kode,
                QtyMasuk = d.Qty,
                QtyKeluar = 0
            }).ToListAsync();

            var badStockQuery = _context.BadStocks
                .Include(b => b.Barang)
                .Where(b => b.Tanggal >= startDate && b.Tanggal <= endDate);

            if (barangId.HasValue)
                badStockQuery = badStockQuery.Where(b => b.BarangId == barangId.Value);

            var badStocks = await badStockQuery.Select(b => new StockMovementViewModel
            {
                Tanggal = b.Tanggal,
                NoReferensi = b.NoBukti,
                TipeTransaksi = "Bad Stock",
                NamaBarang = b.Barang!.Nama,
                KodeBarang = b.Barang.Kode,
                QtyMasuk = 0,
                QtyKeluar = b.Qty
            }).ToListAsync();

            movements.AddRange(sales);
            movements.AddRange(purchases);
            movements.AddRange(badStocks);

            movements = movements.OrderBy(m => m.Tanggal).ThenBy(m => m.NoReferensi).ToList();

            int saldo = 0;
            foreach (var m in movements)
            {
                saldo += m.QtyMasuk - m.QtyKeluar;
                m.Saldo = saldo;
            }

            ViewBag.Barangs = await _context.Barangs.OrderBy(b => b.Nama).ToListAsync();
            return View(movements);
        }

        public async Task<IActionResult> DeadStock(int days = 90)
        {
            ViewBag.Days = days;
            var cutoffDate = DateTime.Now.AddDays(-days);

            var barangs = await _context.Barangs.ToListAsync();
            var result = new List<DeadStockViewModel>();

            foreach (var b in barangs)
            {
                var lastSale = await _context.PenjualanDetails
                    .Where(d => d.BarangId == b.Id)
                    .OrderByDescending(d => d.Penjualan!.Tanggal)
                    .Select(d => d.Penjualan!.Tanggal)
                    .FirstOrDefaultAsync();

                var lastPurchase = await _context.PembelianDetails
                    .Where(d => d.BarangId == b.Id)
                    .OrderByDescending(d => d.Pembelian!.Tanggal)
                    .Select(d => d.Pembelian!.Tanggal)
                    .FirstOrDefaultAsync();

                DateTime? lastTx = null;
                if (lastSale != default && lastPurchase != default)
                    lastTx = lastSale > lastPurchase ? lastSale : lastPurchase;
                else if (lastSale != default)
                    lastTx = lastSale;
                else if (lastPurchase != default)
                    lastTx = lastPurchase;

                if (lastTx == null || lastTx < cutoffDate)
                {
                    result.Add(new DeadStockViewModel
                    {
                        BarangId = b.Id,
                        KodeBarang = b.Kode,
                        NamaBarang = b.Nama,
                        SaldoAkhir = b.SaldoAkhir,
                        LastTransaction = lastTx,
                        DaysSinceLastTransaction = lastTx.HasValue ? (int)(DateTime.Now - lastTx.Value).TotalDays : 999
                    });
                }
            }

            return View(result.OrderByDescending(r => r.DaysSinceLastTransaction).ToList());
        }

        public async Task<IActionResult> FastSlowMoving(int months = 3)
        {
            ViewBag.Months = months;
            var startDate = DateTime.Now.AddMonths(-months);

            var barangs = await _context.Barangs.ToListAsync();
            var result = new List<FastSlowMovingViewModel>();

            foreach (var b in barangs)
            {
                var totalSold = await _context.PenjualanDetails
                    .Where(d => d.BarangId == b.Id && d.Penjualan!.Tanggal >= startDate)
                    .SumAsync(d => d.Qty);

                var totalTx = await _context.PenjualanDetails
                    .Where(d => d.BarangId == b.Id && d.Penjualan!.Tanggal >= startDate)
                    .CountAsync();

                string status;
                if (totalSold > 50) status = "Fast Moving";
                else if (totalSold > 10) status = "Medium Moving";
                else status = "Slow Moving";

                result.Add(new FastSlowMovingViewModel
                {
                    BarangId = b.Id,
                    KodeBarang = b.Kode,
                    NamaBarang = b.Nama,
                    TotalTerjual = totalSold,
                    TotalTransaksi = totalTx,
                    Kategori = b.Kategori?.Nama ?? "-",
                    Status = status
                });
            }

            return View(result.OrderByDescending(r => r.TotalTerjual).ToList());
        }

        public async Task<IActionResult> StockOpnameReport(DateTime? startDate, DateTime? endDate)
        {
            startDate ??= DateTime.Now.AddMonths(-1);
            endDate ??= DateTime.Now;

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            var data = await _context.StockOpnames
                .Include(s => s.Barang)
                .Where(s => s.Tanggal >= startDate && s.Tanggal <= endDate)
                .OrderByDescending(s => s.Tanggal)
                .Select(s => new StockOpnameReportViewModel
                {
                    NoBukti = s.NoBukti,
                    Tanggal = s.Tanggal,
                    KodeBarang = s.Barang!.Kode,
                    NamaBarang = s.Barang.Nama,
                    StokSistem = s.StokSistem,
                    StokFisik = s.StokFisik,
                    Selisih = s.Selisih,
                    Keterangan = s.Keterangan
                })
                .ToListAsync();

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesChartData(int months = 12)
        {
            var startDate = DateTime.Now.AddMonths(-months);
            var data = await _context.Penjualans
                .Where(p => p.Tanggal >= startDate)
                .GroupBy(p => new { p.Tanggal.Year, p.Tanggal.Month })
                .Select(g => new
                {
                    label = g.Key.Year + "-" + g.Key.Month.ToString("D2"),
                    value = g.Sum(p => p.TotalAmount)
                })
                .OrderBy(g => g.label)
                .ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetPurchaseChartData(int months = 12)
        {
            var startDate = DateTime.Now.AddMonths(-months);
            var data = await _context.Pembelians
                .Where(p => p.Tanggal >= startDate)
                .GroupBy(p => new { p.Tanggal.Year, p.Tanggal.Month })
                .Select(g => new
                {
                    label = g.Key.Year + "-" + g.Key.Month.ToString("D2"),
                    value = g.Sum(p => p.TotalAmount)
                })
                .OrderBy(g => g.label)
                .ToListAsync();
            return Json(data);
        }
    }
}
