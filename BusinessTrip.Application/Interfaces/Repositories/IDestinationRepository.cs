using BusinessTrip.Application.Models;
using BusinessTrip.Domain.Entities;


namespace BusinessTrip.Application.Interfaces.Repositories
{
    public interface IDestinationRepository
    {
        Task<PagedResult<Destination>> GetAllAsync(int pageNumber, int pageSize);
        Task<Destination?> GetByIdAsync(int id);
        Task<List<Destination>> GetActiveAsync();
    }
}
