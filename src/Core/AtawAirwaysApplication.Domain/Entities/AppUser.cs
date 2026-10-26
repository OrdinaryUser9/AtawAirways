using AtawAirwaysApplication.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class AppUser : BaseEntity
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] PasswordSalt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiration { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetExpiration { get; set; }
    public Guid? PassengerId { get; set; }
    public Passenger? Passenger { get; set; }
    public List<AppRole> AppRoles { get; set; } = [];

    // public bool IsEmailVerified { get; set; } = false;
    // public string? EmailVerificationToken { get; set; }
    // public DateTime? EmailVerificationExpiration { get; set; }
}