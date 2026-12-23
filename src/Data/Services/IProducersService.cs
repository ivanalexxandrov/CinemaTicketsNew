using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IProducersService
    {

        Task<IEnumerable<Producer>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Producer producer, CancellationToken cancellationToken = default);
        Task<Producer?> UpdateAsync(int id, Producer newProducer, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
