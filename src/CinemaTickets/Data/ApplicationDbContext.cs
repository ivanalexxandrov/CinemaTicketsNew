using cinemaTickets.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data;

// IdentityDbContext is retained so the existing Identity-related migration history remains compatible.
// Authentication is intentionally not registered because this application currently has no login flow.
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Actor> Actors { get; set; } = null!;
    public DbSet<Movie> Movies { get; set; } = null!;
    public DbSet<Actor_Movie> Actors_Movies { get; set; } = null!;
    public DbSet<Cinema> Cinemas { get; set; } = null!;
    public DbSet<Producer> Producers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Actor_Movie>()
            .HasKey(am => new { am.ActorId, am.MovieId });

        modelBuilder.Entity<Actor_Movie>()
            .HasOne(am => am.Movie).WithMany(m => m.Actors_Movies)
            .HasForeignKey(am => am.MovieId);

        modelBuilder.Entity<Actor_Movie>()
            .HasOne(am => am.Actor).WithMany(a => a.Actors_Movies)
            .HasForeignKey(am => am.ActorId);

        modelBuilder.Entity<Movie>()
            .Property(m => m.Price)
            .HasPrecision(10, 2);
    }
}
