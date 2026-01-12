namespace FlightService.Domain;

public class Flight
{
    public string FlightNumber { get; set; } = string.Empty;
    public string CarrierCode { get; set; } = string.Empty;
    public DateTime ScheduleDateTime { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string AircraftType { get; set; } = string.Empty;
}
