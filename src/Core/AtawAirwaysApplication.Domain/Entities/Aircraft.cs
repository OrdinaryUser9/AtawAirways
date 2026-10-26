using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Aircraft : IEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;
    public string RegistrationNumber { get; set; }
    public string Model { get; set; }
    public string Manufacturer { get; set; }
    public int ManufactureYear { get; set; } // Year-Only
    public string IssuerCountry { get; set; }
    public int PassengerCapacity { get; set; }
    public int? TankCapacity { get; set; }
}
