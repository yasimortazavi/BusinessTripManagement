using BusinessTrip.Application.Interfaces.Services;
using BusinessTrip.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace BusinessTrip.Web.Controllers
{
    public class DestinationsController : Controller
    {

        private readonly IDestinationService _destinationService;

        public DestinationsController(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        // GET: DestinationsController
        public async Task<ActionResult> Index(
            int pageNumber = 1,
            string? searchTerm = null,
            bool? isActive = null

            )
        {
            if(pageNumber < 1)
                pageNumber = 1;

            int pageSize = 2;
            var filter = new DestinationFilter
            {
                SearchTerm = searchTerm,
                IsActive = isActive

            };


            var model = await  _destinationService.GetAllAsync(pageNumber, pageSize, filter);

            if (model.TotalPages > 0 && pageNumber > model.TotalPages)
            {
                pageNumber = model.TotalPages;

                model = await _destinationService.GetAllAsync(pageNumber, pageSize, filter);
            
            }
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        { 
            var destination = await _destinationService.GetByIdAsync(id);
            if (destination == null)
            {
                return NotFound();
            }

            return View(destination);

        }
        public async Task<IActionResult> Active()
        {
            var activeDestinations = await _destinationService.GetActiveAsync();
            if (activeDestinations == null)
            {
                return NotFound();
            }

            return View(activeDestinations);
        
        }

        public async Task<IActionResult> Requests(int id)
        {
            var destination = await _destinationService.GetByIdWithRequestsAsync(id);
            if (destination == null)
            {
                return NotFound();
            }

            return View(destination);
        }

        public async Task<IActionResult> RequestCounts()
        {
            var requestCounts = await  _destinationService.GetDestinationRequestCountsAsync();
            return View(requestCounts);
        
        }
    }
}
