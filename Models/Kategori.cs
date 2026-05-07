using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesApp.Models
{
    [Table("Kategori")]
    public class Kategori
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Kategori wajib diisi")]
        [StringLength(100)]
        [Display(Name = "Nama Kategori")]
        public string Nama { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Keterangan { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Barang> Barangs { get; set; } = new List<Barang>();
    }
}
