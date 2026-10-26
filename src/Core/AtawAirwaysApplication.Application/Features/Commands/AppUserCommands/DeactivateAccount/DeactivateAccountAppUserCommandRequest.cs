using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.DeactivateAccount;

public sealed record DeactivateAccountAppUserCommandRequest
    (Guid UserId) : IRequest<IResult>;
