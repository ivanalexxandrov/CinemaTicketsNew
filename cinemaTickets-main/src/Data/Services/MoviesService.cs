using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public sealed class MoviesService(ApplicationDbContext db, ILogger<MoviesService>? logger = null) : IMoviesService
{
    public async Task<IEnumerable<Movie>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Movies.Include(movie => movie.Cinema).AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IEnumerable<Movie>> SearchAsync(string? searchString, CancellationToken cancellationToken = default)
    {
        var movies = db.Movies.Include(movie => movie.Cinema).AsNoTracking();
        if (string.IsNullOrWhiteSpace(searchString))
            return await movies.ToListAsync(cancellationToken);

        var query = searchString.Trim();
        return await movies
            .Where(movie => (movie.Name != null && movie.Name.Contains(query)) ||
                            (movie.Description != null && movie.Description.Contains(query)))
            .ToListAsync(cancellationToken);
    }

    public async Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Movies
            .Include(movie => movie.Cinema)
            .Include(movie => movie.Producer)
            .FirstOrDefaultAsync(movie => movie.Id == id, cancellationToken);

    public async Task AddAsync(Movie movie, CancellationToken cancellationToken = default)
    {
        await db.Movies.AddAsync(movie, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Created movie {MovieId}", movie.Id);
    }

    public async Task<Movie?> UpdateAsync(int id, Movie newMovie, CancellationToken cancellationToken = default)
    {
        var movie = await db.Movies.FindAsync([id], cancellationToken);
        if (movie is null) return null;

        movie.Name = newMovie.Name;
        movie.Description = newMovie.Description;
        movie.Price = newMovie.Price;
        movie.ImageURL = newMovie.ImageURL;
        movie.StartDate = newMovie.StartDate;
        movie.EndDate = newMovie.EndDate;
        movie.MovieCategory = newMovie.MovieCategory;
        movie.CinemaId = newMovie.CinemaId;
        movie.ProducerId = newMovie.ProducerId;
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Updated movie {MovieId}", movie.Id);
        return movie;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var movie = await db.Movies.FindAsync([id], cancellationToken);
        if (movie is null) return;
        db.Movies.Remove(movie);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Deleted movie {MovieId}", id);
    }
}
