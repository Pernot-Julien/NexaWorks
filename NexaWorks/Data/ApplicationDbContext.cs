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

            // Relation 1-N entre Produit et VersionProduit
            modelBuilder.Entity<VersionProduit>()
                .HasOne(v => v.Produit)
                .WithMany(p => p.Versions)
                .HasForeignKey(v => v.IdProduit);

            // Relation plusieurs-à-plusieurs entre Version et Systeme
            modelBuilder.Entity<VersionProduit>()
                .HasMany(v => v.Systemes)
                .WithMany(s => s.Versions)
                .UsingEntity(j => j.ToTable("VersionsSystemes"));

            // Relation 1-N entre VersionProduit et Ticket
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.VersionProduit)
                .WithMany(v => v.Tickets)
                .HasForeignKey(t => t.IdVersion);

            // Relation 1-N entre Systeme et Ticket
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Systeme)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.IdSysteme);
        }
    }
}