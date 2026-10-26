using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.UpdateProfile;

public sealed record UpdateProfileAppUserCommandResponse
    (Guid UserId,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    Guid? PassengerId);
