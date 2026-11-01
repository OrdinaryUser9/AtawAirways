using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.RemoveRole;

public sealed record RemoveRoleFromUserCommandRequest(
    Guid UserId,
    Guid RoleId) : IRequest<IResult>;
