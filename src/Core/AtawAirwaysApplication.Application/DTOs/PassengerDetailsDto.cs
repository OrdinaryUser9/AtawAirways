using AtawAirwaysApplication.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.DTOs;

public class PassengerDetailsDto
{
    public Guid PassportId { get; set; }
    public Gender Gender { get; set; }
    public string PassportNumber { get; set; }
    public string PassportIssuerCountry { get; set; }
    public DateOnly PassportExpirationDate { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string PhoneNumber { get; set; }
}
