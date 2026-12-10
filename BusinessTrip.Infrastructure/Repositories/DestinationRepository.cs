using BusinessTrip.Application.Interfaces.Repositories;
using BusinessTrip.Application.Models;
using BusinessTrip.Application.Models.DTOs.Destination;
using BusinessTrip.Domain.Entities;
using BusinessTrip.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;



namespace BusinessTrip.Infrastructure.Repositories
{
    public class DestinationRepository : IDestinationRepository
    {
        private readonly BusinessTripDbContext _context;

        public DestinationRepository(BusinessTripDbContext businessTripDbContext)
        {
            _context = businessTripDbContext;
        }

        public async Task<PagedResult<DestinationListItemDto>> GetAllAsync(int pageNumber, int pageSize , DestinationFilter filter)
        {
            var query =  _context.Destinations.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(e => e.Name.Contains(filter.SearchTerm));    
            
            }


            if (filter.IsActive.HasValue)
            {
                query = query.Where(e => e.IsActive == filter.IsActive.Value);
            }



            var totalCount =  await query.CountAsync();
    
           
           var destinations =   await query
                .OrderByDescending(e => e.IsActive)
                .ThenByDescending(e => e.Name)
                .Skip((pageNumber - 1) * pageSize )
                .Take(pageSize)
                .Select( e => new DestinationListItemDto { 
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    IsActive    = e.IsActive
                
                })
                .ToListAsync();


  

            return new PagedResult<DestinationListItemDto>
            {
                Items = destinations,
                PageNumber = pageNumber ,
                PageSize   = pageSize,
                TotalCount = totalCount
            };


        }

        public async Task<Destination?> GetByIdAsync(int id)
        {
            return await _context.Destinations
                  .FirstOrDefaultAsync(e => e.Id == id);
        }


        public async Task<Destination?> GetByIdWithRequestsAsync (int id)
        {
            return await _context.Destinations
                    .AsNoTrackingWithIdentityResolution()
                    .Include(e => e.BusinessTripRequests)
                         .ThenInclude(r => r.TripPurpose)
                    .FirstOrDefaultAsync(e => e.Id == id);


        }
        public async Task<List<Destination>> GetActiveAsync()
        {

            return await _context.Destinations
                .AsNoTracking()
                .Where(e => e.IsActive )
                .OrderByDescending(e => e.Name)
                .ToListAsync();

        }
        public async Task<List<DestinationRequestCountDto>> GetDestinationRequestCountsAsync()
        {
            return await _context.Destinations
                .Select(e => new DestinationRequestCountDto
                {
                    Name = e.Name,
                    RequestCount = e.BusinessTripRequests.Count()


                })
                .ToListAsync();
        
        }
    }
}
