using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace cinemaTickets.Data.Services;

public sealed class ProducersService : EntityService<Producer>, IProducersService
{
    private readonly ILogger<ProducersService> _logger;

    public ProducersService(ApplicationDbContext db, ILogger<EntityService<Producer>> entityLogger,
        ILogger<ProducersService> logger) : base(db, entityLogger)
    {
        _logger = logger;
    }

    public override async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var producer = await Db.Producers.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (producer is null)
        {
            _logger.LogWarning("Producer with id {ProducerId} was not found for deletion.", id);
            return;
        }

        Db.Producers.Remove(producer);
        await Db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deleted producer {ProducerId}.", id);
    }
}
