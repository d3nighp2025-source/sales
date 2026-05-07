using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Penjualan")]
    public class Penjualan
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

        [Required(ErrorMessage = "Customer wajib dipilih")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [StringLength(500)]
        public string? Keterangan { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        public virtual ICollection<PenjualanDetail> Details { get; set; } = new List<PenjualanDetail>();
    }
}
