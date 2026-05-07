using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("StockOpname")]
    public class StockOpname
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "No. Bukti")]
        public string NoBukti { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Tanggal { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Barang wajib dipilih")]
        [Display(Name = "Barang")]
        public int BarangId { get; set; }

        [Display(Name = "Stok Sistem")]
        public int StokSistem { get; set; }

        [Display(Name = "Stok Fisik")]
        public int StokFisik { get; set; }

        public int Selisih { get; set; }

        [StringLength(500)]
        public string? Keterangan { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("BarangId")]
        public virtual Barang? Barang { get; set; }
    }
}
