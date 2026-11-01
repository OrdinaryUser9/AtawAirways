using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.AssignRole;

public sealed record AssignRoleToUserCommandRequest(
    Guid UserId,
    Guid RoleId) : IRequest<IResult>;
