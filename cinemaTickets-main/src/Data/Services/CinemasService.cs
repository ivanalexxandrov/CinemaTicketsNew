using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public sealed class CinemasService(ApplicationDbContext db, ILogger<CinemasService>? logger = null) : ICinemasService
{
    public async Task<IEnumerable<Cinema>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Cinemas.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Cinemas.FindAsync([id], cancellationToken);

    public async Task AddAsync(Cinema cinema, CancellationToken cancellationToken = default)
    {
        await db.Cinemas.AddAsync(cinema, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Created cinema {CinemaId}", cinema.Id);
    }

    public async Task<Cinema?> UpdateAsync(int id, Cinema newCinema, CancellationToken cancellationToken = default)
    {
        var cinema = await db.Cinemas.FindAsync([id], cancellationToken);
        if (cinema is null) return null;

        cinema.Name = newCinema.Name;
        cinema.Logo = newCinema.Logo;
        cinema.Description = newCinema.Description;
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Updated cinema {CinemaId}", cinema.Id);
        return cinema;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var cinema = await db.Cinemas.FindAsync([id], cancellationToken);
        if (cinema is null) return;
        db.Cinemas.Remove(cinema);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Deleted cinema {CinemaId}", id);
    }
}
