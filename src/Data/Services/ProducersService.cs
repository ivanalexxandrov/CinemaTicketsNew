using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services;

public sealed class ProducersService(ApplicationDbContext db, ILogger<ProducersService>? logger = null) : IProducersService
{
    public async Task<IEnumerable<Producer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Producers.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Producers.FindAsync([id], cancellationToken);

    public async Task AddAsync(Producer producer, CancellationToken cancellationToken = default)
    {
        await db.Producers.AddAsync(producer, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Created producer {ProducerId}", producer.Id);
    }

    public async Task<Producer?> UpdateAsync(int id, Producer newProducer, CancellationToken cancellationToken = default)
    {
        var producer = await db.Producers.FindAsync([id], cancellationToken);
        if (producer is null) return null;

        producer.FullName = newProducer.FullName;
        producer.ProfilePictureURL = newProducer.ProfilePictureURL;
        producer.Bio = newProducer.Bio;
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Updated producer {ProducerId}", producer.Id);
        return producer;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var producer = await db.Producers.FindAsync([id], cancellationToken);
        if (producer is null) return;
        db.Producers.Remove(producer);
        await db.SaveChangesAsync(cancellationToken);
        logger?.LogInformation("Deleted producer {ProducerId}", id);
    }
}
