using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;
using SalesApp.Models.ViewModels;
using System.Diagnostics;

namespace SalesApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            var model = new DashboardViewModel
            {
                TotalBarang = await _context.Barangs.CountAsync(),
                TotalCustomer = await _context.Customers.CountAsync(),
                TotalSupplier = await _context.Suppliers.CountAsync(),
                TotalPenjualan = await _context.Penjualans.Where(p => p.Tanggal >= startOfMonth).CountAsync(),
                TotalPembelian = await _context.Pembelians.Where(p => p.Tanggal >= startOfMonth).CountAsync(),
                TotalPendapatan = await _context.Penjualans.Where(p => p.Tanggal >= startOfMonth).SumAsync(p => p.TotalAmount),
                TotalPengeluaran = await _context.Pembelians.Where(p => p.Tanggal >= startOfMonth).SumAsync(p => p.TotalAmount),
                TotalBadStock = await _context.BadStocks.Where(b => b.Tanggal >= startOfMonth).SumAsync(b => b.Qty),
                LowStockItems = await _context.Barangs
                    .Where(b => b.SaldoAkhir <= b.StokMinimum)
                    .OrderBy(b => b.SaldoAkhir)
                    .Take(10)
                    .Select(b => new TopBarangViewModel
                    {
                        NamaBarang = b.Nama,
                        SaldoAkhir = b.SaldoAkhir,
                        StokMinimum = b.StokMinimum
                    })
                    .ToListAsync()
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
