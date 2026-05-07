using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Barang")]
    public class Barang
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kode Barang wajib diisi")]
        [StringLength(50)]
        [Display(Name = "Kode Barang")]
        public string Kode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama Barang wajib diisi")]
        [StringLength(200)]
        [Display(Name = "Nama Barang")]
        public string Nama { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Barcode { get; set; }

        [StringLength(50)]
        public string Satuan { get; set; } = "PCS";

        [Display(Name = "Kategori")]
        public int? KategoriId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Harga Beli")]
        public decimal HargaBeli { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Harga Jual")]
        public decimal HargaJual { get; set; }

        [Display(Name = "Stok Minimum")]
        public int StokMinimum { get; set; }

        [Display(Name = "Saldo Awal")]
        public int SaldoAwal { get; set; }

        public int Jual { get; set; }
        public int Beli { get; set; }

        [Display(Name = "Bad Stock (Retur)")]
        public int BadStock { get; set; }

        [Display(Name = "Saldo Akhir")]
        public int SaldoAkhir { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("KategoriId")]
        public virtual Kategori? Kategori { get; set; }

        public virtual ICollection<PenjualanDetail> PenjualanDetails { get; set; } = new List<PenjualanDetail>();
        public virtual ICollection<PembelianDetail> PembelianDetails { get; set; } = new List<PembelianDetail>();
        public virtual ICollection<BadStockTransaction> BadStockTransactions { get; set; } = new List<BadStockTransaction>();
    }
}
