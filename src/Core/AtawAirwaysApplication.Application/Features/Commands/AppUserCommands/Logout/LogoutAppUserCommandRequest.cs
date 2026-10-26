using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Logout;

public sealed record LogoutAppUserCommandRequest
    (Guid UserId) : IRequest<IResult>;

