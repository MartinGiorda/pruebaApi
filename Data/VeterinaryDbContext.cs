using Microsoft.EntityFrameworkCore;
using pruebaApi.Models;

namespace pruebaApi.Data;

public class VeterinaryDbContext : DbContext
{
    public VeterinaryDbContext(DbContextOptions<VeterinaryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Animal> Animals => Set<Animal>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Attention> Attentions => Set<Attention>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Owner>()
            .HasIndex(owner => owner.Dni)
            .IsUnique();

        modelBuilder.Entity<Animal>()
            .HasOne(animal => animal.Owner)
            .WithMany(owner => owner.Animals)
            .HasForeignKey(animal => animal.OwnerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Attention>()
            .HasOne(attention => attention.Animal)
            .WithMany(animal => animal.Attentions)
            .HasForeignKey(attention => attention.AnimalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
