using Microsoft.EntityFrameworkCore;
using FreelanceMarket.Models;

namespace FreelanceMarket.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
        {

        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<IlanModel> Ilanlar { get; set; }
        public DbSet<IsIlanModel> IsIlanlari { get; set; }
        public DbSet<TeklifModel> Teklifler { get; set; }
        public DbSet<KullaniciTercihModel> KullaniciTercihleri { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Decimal alanlar için precision ve scale belirtme
            modelBuilder.Entity<IsIlanModel>()
                .Property(x => x.Fiyat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TeklifModel>()
                .Property(x => x.TeklifFiyat)
                .HasPrecision(18, 2);
        }
    }
}