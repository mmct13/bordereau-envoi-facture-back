using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Domain.Entities;

namespace NumeroBordereaux.Persistence.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Bordereau> Bordereaux { get; set; }
    public DbSet<PieceTransmise> PiecesTransmises { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Entite> Entites { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<JournalEntry> Journal { get; set; }
    public DbSet<SequenceNumerotation> SequencesNumerotation { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration de SequenceNumerotation : unique par code entité et année
        modelBuilder.Entity<SequenceNumerotation>()
            .HasIndex(s => new { s.CodeEntite, s.Annee })
            .IsUnique();

        // Configuration de Utilisateur : unique sur Email et Matricule
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Matricule)
            .IsUnique();

        // Configuration de Bordereau : relation avec PiecesTransmises
        modelBuilder.Entity<Bordereau>()
            .HasMany(b => b.PiecesJointeBord)
            .WithOne(p => p.Bordereau)
            .HasForeignKey(p => p.BordereauId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
