namespace SalesApp.Models.ViewModels
{
    public class PenjualanViewModel
    {
        public Penjualan Penjualan { get; set; } = new();
        public List<PenjualanDetailViewModel> Details { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
    }

    public class PenjualanDetailViewModel
    {
        public int BarangId { get; set; }
        public string NamaBarang { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal HargaJual { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PembelianViewModel
    {
        public Pembelian Pembelian { get; set; } = new();
        public List<PembelianDetailViewModel> Details { get; set; } = new();
        public List<Supplier> Suppliers { get; set; } = new();
    }

    public class PembelianDetailViewModel
    {
        public int BarangId { get; set; }
        public string NamaBarang { get; set; } = string.Empty;
        public int Qty { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal Subtotal { get; set; }
    }
}
