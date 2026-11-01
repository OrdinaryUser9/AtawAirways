using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Booking : BaseEntity
{
    public string Seat { get; set; }
    public bool IsCheckedIn { get; set; } = false;
    public DateTime? CheckedInAt { get; set; }
    public TravelClass TravelClass { get; set; }
    public Guid PassengerId { get; set; }
    public Passenger Passenger { get; set; }
    public Guid FlightId { get; set; }
    public Flight Flight { get; set; }
}
