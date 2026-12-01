using BusinessTrip.Application.Interfaces.Services;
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
        public async Task<ActionResult> Index(int pageNumber = 1)
        {
            if(pageNumber < 1)
                pageNumber = 1;

            int pageSize = 2;

            var model = await  _destinationService.GetAllAsync(pageNumber, pageSize);

            if (model.TotalPages > 0 && pageNumber > model.TotalPages)
            {
                pageNumber = model.TotalPages;

                model = await _destinationService.GetAllAsync(pageNumber, pageSize);
            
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
    }
}
