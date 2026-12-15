using cinemaTickets.Models;
using Microsoft.Extensions.Logging;

namespace cinemaTickets.Data.Services;

public sealed class ActorsService : EntityService<Actor>, IActorsService
{
    public ActorsService(ApplicationDbContext db, ILogger<EntityService<Actor>> logger)
        : base(db, logger) { }
}
