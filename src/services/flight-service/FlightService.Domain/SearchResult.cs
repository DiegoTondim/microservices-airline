namespace FlightService.Domain;

public class SearchResult
{
    public IEnumerable<Flight> OutboundFlights { get; set; } = Enumerable.Empty<Flight>();
    public IEnumerable<Flight> InboundFlights { get; set; } = Enumerable.Empty<Flight>();
}