using FlightService.Domain;

namespace FlightService.Application;

public interface IFlightSearchService
{
    Task<SearchResult> SearchFlightsAsync(SearchCriteria criteria);
}