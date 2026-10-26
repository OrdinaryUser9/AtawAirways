using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Passenger : BaseEntity
{
    public string FirstName { get; set; }
    public string? MiddleName { get; set; } // may discard
    public string? LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PassportNumber { get; set; }
    public string PassportIssuerCountry { get; set; }
    public DateOnly PassportExpirationDate { get; set; }
    public Guid? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }
    public List<Booking> Bookings { get; set; } = [];
}
