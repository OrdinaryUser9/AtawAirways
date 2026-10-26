using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Enums;

namespace AtawAirwaysApplication.Domain.Entities;

public class Worker : BaseEntity
{
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PassportNumber { get; set; }
    public string PassportIssuerCountry { get; set; }
    public DateOnly PassportExpirationDate { get; set; }
    public Guid PositionId { get; set; }
    public Position Position { get; set; }
    public Guid AirportId { get; set; }
    public Airport Airport { get; set; }
}
