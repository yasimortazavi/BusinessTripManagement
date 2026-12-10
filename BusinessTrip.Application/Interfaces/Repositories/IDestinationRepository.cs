using BusinessTrip.Application.Models;
using BusinessTrip.Application.Models.DTOs.Destination;
using BusinessTrip.Domain.Entities;


namespace BusinessTrip.Application.Interfaces.Repositories
{
    public interface IDestinationRepository
    {
        Task<PagedResult<DestinationListItemDto>> GetAllAsync(int pageNumber, int pageSize , DestinationFilter filter);
        Task<Destination?> GetByIdAsync(int id);
        Task<List<Destination>> GetActiveAsync();
        Task<Destination?> GetByIdWithRequestsAsync(int id);
        Task<List<DestinationRequestCountDto>> GetDestinationRequestCountsAsync();
    }
}
