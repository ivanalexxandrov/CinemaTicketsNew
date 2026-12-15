using cinemaTickets.Data.Enums;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data;

public static class ApplicationDbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Cinemas.AnyAsync(cancellationToken)) return;

        var cinemas = new List<Cinema>
        {
            new() { Name = "Cinema 1", Logo = "/images/placeholder.svg", Description = "Cinema 1" },
            new() { Name = "Cinema 2", Logo = "/images/placeholder.svg", Description = "Cinema 2" },
            new() { Name = "Cinema 3", Logo = "/images/placeholder.svg", Description = "Cinema 3" },
            new() { Name = "Cinema 4", Logo = "/images/placeholder.svg", Description = "Cinema 4" },
            new() { Name = "Cinema 5", Logo = "/images/placeholder.svg", Description = "Cinema 5" }
        };

        var actors = Enumerable.Range(1, 5).Select(i => new Actor
        {
            FullName = $"Actor {i}",
            Bio = $"Biography of actor {i}",
            ProfilePictureURL = "/images/placeholder.svg"
        }).ToList();

        var producers = Enumerable.Range(1, 5).Select(i => new Producer
        {
            FullName = $"Producer {i}",
            Bio = $"Biography of producer {i}",
            ProfilePictureURL = "/images/placeholder.svg"
        }).ToList();

        db.Cinemas.AddRange(cinemas);
        db.Actors.AddRange(actors);
        db.Producers.AddRange(producers);
        await db.SaveChangesAsync(cancellationToken);

        var movies = new List<Movie>
        {
            new() { Name = "Life", Description = "Life documentary.", Price = 39.50m, ImageURL = "/images/placeholder.svg", StartDate = DateTime.Today.AddDays(-10), EndDate = DateTime.Today.AddDays(10), Cinema = cinemas[2], Producer = producers[2], MovieCategory = MovieCategory.Documentary },
            new() { Name = "The Shawshank Redemption", Description = "A story of hope and friendship.", Price = 29.50m, ImageURL = "/images/placeholder.svg", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(3), Cinema = cinemas[0], Producer = producers[0], MovieCategory = MovieCategory.Drama },
            new() { Name = "Ghost", Description = "A romantic fantasy film.", Price = 39.50m, ImageURL = "/images/placeholder.svg", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(7), Cinema = cinemas[3], Producer = producers[3], MovieCategory = MovieCategory.Horror }
        };
        db.Movies.AddRange(movies);

        var links = new List<Actor_Movie>
        {
            new() { Actor = actors[0], Movie = movies[0] },
            new() { Actor = actors[2], Movie = movies[0] },
            new() { Actor = actors[0], Movie = movies[1] },
            new() { Actor = actors[3], Movie = movies[1] },
            new() { Actor = actors[1], Movie = movies[2] },
            new() { Actor = actors[4], Movie = movies[2] }
        };
        db.Actors_Movies.AddRange(links);
        await db.SaveChangesAsync(cancellationToken);
    }
}
