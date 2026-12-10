using BusinessTrip.Application.Interfaces.Repositories;
using BusinessTrip.Application.Interfaces.Services;
using BusinessTrip.Application.Models;
using BusinessTrip.Application.Models.DTOs.Destination;
using BusinessTrip.Domain.Entities;
using System;


namespace BusinessTrip.Application.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly IDestinationRepository _destinationRepository;

        public DestinationService(IDestinationRepository destinationRepository)
        {
            _destinationRepository = destinationRepository;
        }

        public Task<PagedResult<DestinationListItemDto>> GetAllAsync(int pageNumber, int pageSize , DestinationFilter filter)
        {
          return  _destinationRepository.GetAllAsync(pageNumber, pageSize, filter);
        }
        public Task<Destination?> GetByIdAsync(int id)
        { 
            return _destinationRepository.GetByIdAsync(id);
        
        }

        public Task<List<Destination>> GetActiveAsync()
        {
            return _destinationRepository.GetActiveAsync();
        }

        public Task<Destination?> GetByIdWithRequestsAsync(int id)
        {
            return _destinationRepository.GetByIdWithRequestsAsync(id);
        }

        public Task<List<DestinationRequestCountDto>> GetDestinationRequestCountsAsync()
        {
             return _destinationRepository.GetDestinationRequestCountsAsync();
        }
    }
}
