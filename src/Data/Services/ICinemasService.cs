using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface ICinemasService
    {
        Task<IEnumerable<Cinema>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Cinema cinema, CancellationToken cancellationToken = default);
        Task<Cinema?> UpdateAsync(int id, Cinema newCinema, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
