using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.RefreshToken;

public sealed record RefreshTokenAppUserCommandRequest
    (string AccessToken,
    string RefreshToken) : IRequest<IDataResult<RefreshTokenAppUserCommandResponse>>;
