namespace FlightService.Domain;

public record SearchCriteria
{
    public string Origin { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public DateTime? DepartureDateFrom { get; init; }
    public DateTime? DepartureDateTo { get; init; }
    public bool ReturnTrip { get; init; }
    public DateTime? ReturnDateFrom { get; init; }
    public DateTime? ReturnDateTo { get; init; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Origin))
            throw new ArgumentException("Origin is required.");
        if (string.IsNullOrWhiteSpace(Destination))
            throw new ArgumentException("Destination is required.");
        if (Origin == Destination)
            throw new ArgumentException("Origin and Destination must be different.");
        if (!DepartureDateFrom.HasValue || !DepartureDateTo.HasValue)
            throw new ArgumentException("Departure date range is required.");
        if (DepartureDateFrom > DepartureDateTo)
            throw new ArgumentException("Departure date from cannot be after to.");
        if (ReturnTrip)
        {
            if (!ReturnDateFrom.HasValue || !ReturnDateTo.HasValue)
                throw new ArgumentException("Return date range is required for return trips.");
            if (ReturnDateFrom < DepartureDateTo)
                throw new ArgumentException("Return date from must be after departure date to.");
            if (ReturnDateFrom > ReturnDateTo)
                throw new ArgumentException("Return date from cannot be after to.");
        }
    }
}