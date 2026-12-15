using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cinemaTickets.Data.Services;

public class EntityService<T> : IEntityService<T> where T : class
{
    protected readonly ApplicationDbContext Db;
    private readonly DbSet<T> _entities;
    private readonly ILogger<EntityService<T>> _logger;

    public EntityService(ApplicationDbContext db, ILogger<EntityService<T>> logger)
    {
        Db = db;
        _entities = db.Set<T>();
        _logger = logger;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _entities.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _entities.FindAsync([id], cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _entities.AddAsync(entity, cancellationToken);
        await Db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created {EntityType}", typeof(T).Name);
    }

    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        _entities.Update(entity);
        await Db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated {EntityType}", typeof(T).Name);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _entities.FindAsync([id], cancellationToken);
        if (entity is null)
        {
            _logger.LogWarning("Cannot delete missing {EntityType} with id {Id}", typeof(T).Name, id);
            return;
        }

        _entities.Remove(entity);
        await Db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted {EntityType} with id {Id}", typeof(T).Name, id);
    }
}
