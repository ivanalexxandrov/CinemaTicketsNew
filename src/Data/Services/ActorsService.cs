using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public sealed class ActorsService(ApplicationDbContext db, ILogger<ActorsService>? logger = null) : IActorsService
{
    public async Task<IEnumerable<Actor>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Actors.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Actors.FindAsync([id], cancellationToken);

    public async Task AddAsync(Actor actor, CancellationToken cancellationToken = default)
    {
        await db.Actors.AddAsync(actor, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Created actor {ActorId}", actor.Id);
    }

    public async Task<Actor?> UpdateAsync(int id, Actor newActor, CancellationToken cancellationToken = default)
    {
        var actor = await db.Actors.FindAsync([id], cancellationToken);
        if (actor is null) return null;

        actor.FullName = newActor.FullName;
        actor.ProfilePictureURL = newActor.ProfilePictureURL;
        actor.Bio = newActor.Bio;
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Updated actor {ActorId}", actor.Id);
        return actor;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var actor = await db.Actors.FindAsync([id], cancellationToken);
        if (actor is null) return;
        db.Actors.Remove(actor);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Deleted actor {ActorId}", id);
    }
}
