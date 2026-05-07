using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Supplier")]
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kode Supplier wajib diisi")]
        [StringLength(50)]
        [Display(Name = "Kode Supplier")]
        public string Kode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama Supplier wajib diisi")]
        [StringLength(200)]
        [Display(Name = "Nama Supplier")]
        public string Nama { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Alamat { get; set; }

        [StringLength(20)]
        public string? Telepon { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Pembelian> Pembelians { get; set; } = new List<Pembelian>();
    }
}
