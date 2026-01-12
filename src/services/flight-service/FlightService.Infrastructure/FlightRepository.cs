using System.Text.Json;
using Microsoft.Extensions.Logging;
using FlightService.Domain;
using System.Reflection;

namespace FlightService.Infrastructure;

public class FlightRepository : IFlightRepository
{
    private static List<Flight> _flights;

    static FlightRepository()
    {
        // Load from JSON
        var json = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}/flights.json");
        _flights = JsonSerializer.Deserialize<List<Flight>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Flight>();
    }

    public FlightRepository(ILogger<FlightRepository> logger)
    {
        logger.LogInformation("FlightRepository initialized with {Count} flights", _flights.Count);
    }

    public Task<SearchResult> SearchFlightsAsync(SearchCriteria criteria)
    {
        var outbound = _flights.Where(f =>
            f.Origin == criteria.Origin &&
            f.Destination == criteria.Destination &&
            f.ScheduleDateTime >= criteria.DepartureDateFrom &&
            f.ScheduleDateTime <= criteria.DepartureDateTo
        );

        IEnumerable<Flight> inbound = Enumerable.Empty<Flight>();
        if (criteria.ReturnTrip)
        {
            inbound = _flights.Where(f =>
                f.Origin == criteria.Destination &&
                f.Destination == criteria.Origin &&
                f.ScheduleDateTime >= criteria.ReturnDateFrom &&
                f.ScheduleDateTime <= criteria.ReturnDateTo
            );
        }

        var result = new SearchResult
        {
            OutboundFlights = outbound,
            InboundFlights = inbound
        };

        return Task.FromResult(result);
    }
}