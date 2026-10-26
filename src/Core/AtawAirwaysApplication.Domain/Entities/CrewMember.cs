using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class CrewMember : BaseEntity
{
    public CrewPosition CrewPosition { get; set; }
    public Guid WorkerId { get; set; }
    public Worker Worker { get; set; }
    public Guid FlightId { get; set; }
    public Flight Flight { get; set; }
}
