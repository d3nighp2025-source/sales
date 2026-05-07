using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("PembelianDetail")]
    public class PembelianDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PembelianId { get; set; }

        [Required]
        [Display(Name = "Barang")]
        public int BarangId { get; set; }

        [Required]
        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Harga Beli")]
        public decimal HargaBeli { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [ForeignKey("PembelianId")]
        public virtual Pembelian? Pembelian { get; set; }

        [ForeignKey("BarangId")]
        public virtual Barang? Barang { get; set; }
    }
}
