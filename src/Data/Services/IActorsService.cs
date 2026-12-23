using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IActorsService
    {
        Task<IEnumerable<Actor>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Actor actor, CancellationToken cancellationToken = default);
        Task<Actor?> UpdateAsync(int id, Actor newActor, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
