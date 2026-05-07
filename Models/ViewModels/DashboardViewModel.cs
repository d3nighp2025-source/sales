namespace SalesApp.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBarang { get; set; }
        public int TotalCustomer { get; set; }
        public int TotalSupplier { get; set; }
        public int TotalPenjualan { get; set; }
        public int TotalPembelian { get; set; }
        public decimal TotalPendapatan { get; set; }
        public decimal TotalPengeluaran { get; set; }
        public int TotalBadStock { get; set; }
        public List<ChartData> SalesChartData { get; set; } = new();
        public List<ChartData> PurchaseChartData { get; set; } = new();
        public List<TopBarangViewModel> TopSellingItems { get; set; } = new();
        public List<TopBarangViewModel> LowStockItems { get; set; } = new();
    }

    public class ChartData
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class TopBarangViewModel
    {
        public string NamaBarang { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal Total { get; set; }
        public int SaldoAkhir { get; set; }
        public int StokMinimum { get; set; }
    }
}
