using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangePassword;

public sealed record ChangePasswordAppUserCommandRequest
    (Guid UserId,
    string CurrentPassword,
    string NewPassword) : IRequest<IResult>;
