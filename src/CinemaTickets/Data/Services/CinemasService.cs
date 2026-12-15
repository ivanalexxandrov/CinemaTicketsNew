using cinemaTickets.Models;
using Microsoft.Extensions.Logging;

namespace cinemaTickets.Data.Services;

public sealed class CinemasService : EntityService<Cinema>, ICinemasService
{
    public CinemasService(ApplicationDbContext db, ILogger<EntityService<Cinema>> logger)
        : base(db, logger) { }
}
