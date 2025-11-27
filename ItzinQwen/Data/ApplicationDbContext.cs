using Microsoft.EntityFrameworkCore;
using ItzinQwen.Models;

namespace ItzinQwen.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Hexagram> Hexagrams { get; set; }
    public DbSet<HexagramLine> HexagramLines { get; set; }
    public DbSet<Consultation> Consultations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.PreferredLanguage).HasDefaultValue("en");
        });

        // Configure Hexagram entity
        modelBuilder.Entity<Hexagram>(entity =>
        {
            entity.HasKey(e => e.HexagramId);
            entity.HasIndex(e => e.Number).IsUnique();
            entity.Property(e => e.Number).IsRequired();
        });

        // Configure HexagramLine entity
        modelBuilder.Entity<HexagramLine>(entity =>
        {
            entity.HasKey(e => e.LineId);
            entity.HasOne(d => d.Hexagram)
                .WithMany(p => p.Lines)
                .HasForeignKey(d => d.HexagramId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // Configure Consultation entity
        modelBuilder.Entity<Consultation>(entity =>
        {
            entity.HasKey(e => e.ConsultationId);
            entity.HasOne(d => d.User)
                .WithMany(p => p.Consultations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.PrimaryHexagram)
                .WithMany(p => p.PrimaryConsultations)
                .HasForeignKey(d => d.PrimaryHexagramId)
                .OnDelete(DeleteBehavior.ClientSetNull);
            entity.HasOne(d => d.RelatingHexagram)
                .WithMany(p => p.RelatingConsultations)
                .HasForeignKey(d => d.RelatingHexagramId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Seed data for hexagrams can be added here if needed
    }
}