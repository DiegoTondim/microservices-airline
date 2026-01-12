using FlightService.Domain;

namespace FlightService.Infrastructure;

public interface IFlightRepository
{
    Task<SearchResult> SearchFlightsAsync(SearchCriteria criteria);
}