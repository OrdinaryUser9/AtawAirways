using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Login;

public sealed record LoginAppUserCommandRequest
    (string Email,
    string Password) : IRequest<IDataResult<LoginAppUserCommandResponse>>;
