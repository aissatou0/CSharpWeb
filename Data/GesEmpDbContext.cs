using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesEmpDbContext : DbContext
    {
        public DbSet<Departement> Departements { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Departement>()
                .ToTable("departements");

            modelBuilder.Entity<Departement>()
                .HasKey(d => d.Id);

            modelBuilder.Entity<Departement>()
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            // modelBuilder.Entity<Departement>()
            //     .Property(d => d.DateCreation)
            //     .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=GesEmpDB;Username=postgres;Password=Passer@123$#;"
            );
        }
    }
}
