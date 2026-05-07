using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("PenjualanDetail")]
    public class PenjualanDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PenjualanId { get; set; }

        [Required]
        [Display(Name = "Barang")]
        public int BarangId { get; set; }

        [Required]
        public int Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Harga Jual")]
        public decimal HargaJual { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [ForeignKey("PenjualanId")]
        public virtual Penjualan? Penjualan { get; set; }

        [ForeignKey("BarangId")]
        public virtual Barang? Barang { get; set; }
    }
}
