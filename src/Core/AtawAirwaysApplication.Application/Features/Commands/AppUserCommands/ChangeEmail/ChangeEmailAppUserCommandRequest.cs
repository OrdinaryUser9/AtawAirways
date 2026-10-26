using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangeEmail;

public sealed record ChangeEmailAppUserCommandRequest
    (Guid UserId,
    string NewEmail) : IRequest<IResult>;
