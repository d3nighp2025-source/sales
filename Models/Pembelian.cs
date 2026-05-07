using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Pembelian")]
    public class Pembelian
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "No. Faktur")]
        public string NoFaktur { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime Tanggal { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Supplier wajib dipilih")]
        [Display(Name = "Supplier")]
        public int SupplierId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [StringLength(500)]
        public string? Keterangan { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("SupplierId")]
        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<PembelianDetail> Details { get; set; } = new List<PembelianDetail>();
    }
}
