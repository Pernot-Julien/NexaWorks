using NexaWorks.Models;
using Microsoft.EntityFrameworkCore;

namespace NexaWorks.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Produit> Produits { get; set; }

        public DbSet<VersionProduit> VersionsProduits { get; set; }

        public DbSet<Systeme> Systemes { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation plusieurs-à-plusieurs entre Version et Systeme
            modelBuilder.Entity<VersionProduit>()
                .HasMany(v => v.Systemes)
                .WithMany(s => s.Versions)
                .UsingEntity(j => j.ToTable("VersionsSystemes"));
        }
    }
}