using Microsoft.EntityFrameworkCore;
using Petopia.DAL.Models;

namespace Petopia.DAL.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Shelter> Shelters => Set<Shelter>();
    public DbSet<AdoptionApplication> AdoptionApplications => Set<AdoptionApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Pets)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Shelter>(entity =>
        {
            entity.Property(s => s.Name).HasMaxLength(150).IsRequired();
            entity.Property(s => s.Address).HasMaxLength(300).IsRequired();
            entity.Property(s => s.Phone).HasMaxLength(50);
            entity.Property(s => s.Email).HasMaxLength(150);
        });

        modelBuilder.Entity<AdoptionApplication>(entity =>
        {
            entity.Property(a => a.Status).HasMaxLength(50).IsRequired();
            entity.Property(a => a.Notes).HasMaxLength(1000);

            entity.HasOne(a => a.Pet)
                .WithMany()
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.ApplicantUser)
                .WithMany()
                .HasForeignKey(a => a.ApplicantUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}