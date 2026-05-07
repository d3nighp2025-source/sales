using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kode Customer wajib diisi")]
        [StringLength(50)]
        [Display(Name = "Kode Customer")]
        public string Kode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama Customer wajib diisi")]
        [StringLength(200)]
        [Display(Name = "Nama Customer")]
        public string Nama { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Alamat { get; set; }

        [StringLength(20)]
        public string? Telepon { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Penjualan> Penjualans { get; set; } = new List<Penjualan>();
    }
}
