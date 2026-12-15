using Microsoft.Extensions.Logging;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public sealed class MoviesService : IMoviesService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<MoviesService> _logger;

    public MoviesService(ApplicationDbContext db, ILogger<MoviesService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Movie>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Movies.AsNoTracking().Include(m => m.Cinema).Include(m => m.Producer)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Movie>> SearchAsync(string search, CancellationToken cancellationToken = default)
    {
        var query = _db.Movies.AsNoTracking().Include(m => m.Cinema).Include(m => m.Producer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(m => m.Name.Contains(term) || m.Description.Contains(term));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _db.Movies.AsNoTracking().Include(m => m.Cinema).Include(m => m.Producer)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task AddAsync(Movie movie, CancellationToken cancellationToken = default)
    {
        await _db.Movies.AddAsync(movie, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created movie {MovieName}", movie.Name);
    }

    public async Task UpdateAsync(Movie movie, CancellationToken cancellationToken = default)
    {
        _db.Movies.Update(movie);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated movie {MovieId}", movie.Id);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var movie = await _db.Movies.FindAsync([id], cancellationToken);
        if (movie is null) return;
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted movie {MovieId}", id);
    }
}
