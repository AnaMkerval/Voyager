using Microsoft.AspNetCore.Mvc;
using Voyager.Application.DTOs;
using Voyager.Application.ServiceInterfaces;
using Voyager.Domain.Enums;

namespace Voyager.API.Controllers
{
    [ApiController]
    [Route("api/trips")]
    public class TripController : Controller
    {
        private readonly ITripService _tripService;

        public TripController(ITripService tripService)
        {
            _tripService = tripService;
        }

        private Guid CurrentUserId => (Guid)HttpContext.Items["UserId"]!;

        [HttpPost]
        public async Task<IActionResult> CreateTrip([FromBody] CreateTripRequest request)
        {
            var id = await _tripService.CreateTripAsync(CurrentUserId, request);
            return Ok(new { id });
        }


        [HttpGet]
        public async Task<ActionResult<List<TripBudgetListItemDto>>> GetTrips([FromQuery] TripStatus? status)
        {
            var trips = await _tripService.GetTripsAsync(CurrentUserId, status);
            return Ok(trips);
        }


        [HttpGet("{tripId:guid}")]
        public async Task<ActionResult<TripBudgetDetailsDto>> GetTrip([FromRoute] Guid tripId)
        {
            var dto = await _tripService.GetTripDetailsAsync(CurrentUserId, tripId);
            return Ok(dto);
        }


        [HttpPut("{tripId:guid}/categories")]
        public async Task<IActionResult> UpdateBudgets([FromRoute] Guid tripId, [FromBody] UpdateTripCategoriesRequest request)
        {
            await _tripService.UpdateTripCategoryBudgetsAsync(CurrentUserId, tripId, request);
            return Ok();
        }

        [HttpPost("{tripId:guid}/expenses")]
        public async Task<IActionResult> AddExpense([FromRoute] Guid tripId, [FromBody] CreateExpenseRequest request)
        {
            var id = await _tripService.AddExpenseAsync(CurrentUserId, tripId, request);
            return Ok(new { id });
        }
        [HttpDelete("{tripId:guid}")]
        public async Task<IActionResult> DeleteTrip([FromRoute] Guid tripId)
        {
            await _tripService.DeleteTripAsync(CurrentUserId, tripId);
            return NoContent();
        }
    }
}
