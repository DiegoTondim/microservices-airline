using FlightService.Domain;
using FlightService.Infrastructure;

namespace FlightService.Application;

public class FlightSearchService : IFlightSearchService
{
    private readonly IFlightRepository _flightRepository;

    public FlightSearchService(IFlightRepository flightRepository)
    {
        _flightRepository = flightRepository;
    }

    public async Task<SearchResult> SearchFlightsAsync(SearchCriteria criteria)
    {
        criteria.Validate();
        return await _flightRepository.SearchFlightsAsync(criteria);
    }
}