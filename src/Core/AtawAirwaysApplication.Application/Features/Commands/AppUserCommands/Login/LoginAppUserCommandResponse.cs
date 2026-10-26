using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Login;

public sealed record LoginAppUserCommandResponse
    (string? AccessToken,
    string? RefreshToken,
    DateTime? ExpirationDate);
