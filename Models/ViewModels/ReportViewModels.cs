namespace SalesApp.Models.ViewModels
{
    public class StockPositionViewModel
    {
        public int BarangId { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public string Satuan { get; set; } = string.Empty;
        public int SaldoAwal { get; set; }
        public int Beli { get; set; }
        public int Jual { get; set; }
        public int BadStock { get; set; }
        public int SaldoAkhir { get; set; }
        public decimal HargaBeli { get; set; }
        public decimal HargaJual { get; set; }
        public decimal NilaiBeli { get; set; }
        public decimal NilaiJual { get; set; }
    }

    public class StockMovementViewModel
    {
        public DateTime Tanggal { get; set; }
        public string NoReferensi { get; set; } = string.Empty;
        public string TipeTransaksi { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public string KodeBarang { get; set; } = string.Empty;
        public int QtyMasuk { get; set; }
        public int QtyKeluar { get; set; }
        public int Saldo { get; set; }
    }

    public class DeadStockViewModel
    {
        public int BarangId { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int SaldoAkhir { get; set; }
        public DateTime? LastTransaction { get; set; }
        public int DaysSinceLastTransaction { get; set; }
    }

    public class FastSlowMovingViewModel
    {
        public int BarangId { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int TotalTerjual { get; set; }
        public int TotalTransaksi { get; set; }
        public string Kategori { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class StockOpnameReportViewModel
    {
        public string NoBukti { get; set; } = string.Empty;
        public DateTime Tanggal { get; set; }
        public string KodeBarang { get; set; } = string.Empty;
        public string NamaBarang { get; set; } = string.Empty;
        public int StokSistem { get; set; }
        public int StokFisik { get; set; }
        public int Selisih { get; set; }
        public string? Keterangan { get; set; }
    }

    public class ReportFilterViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? BarangId { get; set; }
        public string? ReportType { get; set; }
    }
}
