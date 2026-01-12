using FlightService.Application;
using FlightService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FlightService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightSearchService _flightSearchService;

    public FlightsController(IFlightSearchService flightSearchService)
    {
        _flightSearchService = flightSearchService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchFlights(
        [FromQuery] string origin,
        [FromQuery] string destination,
        [FromQuery] DateTime departureDateFrom,
        [FromQuery] DateTime departureDateTo,
        [FromQuery] bool returnTrip = false,
        [FromQuery] DateTime? returnDateFrom = null,
        [FromQuery] DateTime? returnDateTo = null)
    {
        var criteria = new SearchCriteria
        {
            Origin = origin,
            Destination = destination,
            DepartureDateFrom = departureDateFrom,
            DepartureDateTo = departureDateTo,
            ReturnTrip = returnTrip,
            ReturnDateFrom = returnDateFrom,
            ReturnDateTo = returnDateTo
        };

        try
        {
            var result = await _flightSearchService.SearchFlightsAsync(criteria);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}