using AtawAirwaysApplication.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Flight : BaseEntity
{
    public DateTime FlightTime { get; set; }
    public TimeSpan FlightDuration { get; set; }
    public Guid AircraftId { get; set; }
    public Aircraft Aircraft { get; set; }
    public Guid FromAirportId { get; set; }
    public Airport FromAirport { get; set; }
    public Guid ToAirportId { get; set; }
    public Airport ToAirport { get; set; }
    public List<Booking> Bookings { get; set; } = [];
    public List<CrewMember> CrewMembers { get; set; } = [];
}
