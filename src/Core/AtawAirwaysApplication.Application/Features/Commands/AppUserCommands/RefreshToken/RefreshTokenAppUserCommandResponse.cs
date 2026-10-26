using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.RefreshToken;

public sealed record RefreshTokenAppUserCommandResponse
    (string? AccessToken,
    string? RefreshToken,
    DateTime? ExpirationDate);
