using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalesApp.Models;

namespace SalesApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Kategori> Kategoris { get; set; }
        public DbSet<Barang> Barangs { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Penjualan> Penjualans { get; set; }
        public DbSet<PenjualanDetail> PenjualanDetails { get; set; }
        public DbSet<Pembelian> Pembelians { get; set; }
        public DbSet<PembelianDetail> PembelianDetails { get; set; }
        public DbSet<BadStockTransaction> BadStocks { get; set; }
        public DbSet<StockOpname> StockOpnames { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Barang>(entity =>
            {
                entity.HasIndex(e => e.Kode).IsUnique();
                entity.HasIndex(e => e.Barcode);
                entity.HasOne(e => e.Kategori)
                      .WithMany(k => k.Barangs)
                      .HasForeignKey(e => e.KategoriId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Customer>(entity =>
            {
                entity.HasIndex(e => e.Kode).IsUnique();
            });

            builder.Entity<Supplier>(entity =>
            {
                entity.HasIndex(e => e.Kode).IsUnique();
            });

            builder.Entity<Penjualan>(entity =>
            {
                entity.HasIndex(e => e.NoFaktur).IsUnique();
                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.Penjualans)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<PenjualanDetail>(entity =>
            {
                entity.HasOne(e => e.Penjualan)
                      .WithMany(p => p.Details)
                      .HasForeignKey(e => e.PenjualanId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Barang)
                      .WithMany(b => b.PenjualanDetails)
                      .HasForeignKey(e => e.BarangId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Pembelian>(entity =>
            {
                entity.HasIndex(e => e.NoFaktur).IsUnique();
                entity.HasOne(e => e.Supplier)
                      .WithMany(s => s.Pembelians)
                      .HasForeignKey(e => e.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<PembelianDetail>(entity =>
            {
                entity.HasOne(e => e.Pembelian)
                      .WithMany(p => p.Details)
                      .HasForeignKey(e => e.PembelianId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Barang)
                      .WithMany(b => b.PembelianDetails)
                      .HasForeignKey(e => e.BarangId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<BadStockTransaction>(entity =>
            {
                entity.HasIndex(e => e.NoBukti).IsUnique();
                entity.HasOne(e => e.Barang)
                      .WithMany(b => b.BadStockTransactions)
                      .HasForeignKey(e => e.BarangId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<StockOpname>(entity =>
            {
                entity.HasIndex(e => e.NoBukti).IsUnique();
            });
        }
    }
}
