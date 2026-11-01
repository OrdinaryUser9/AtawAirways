using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.Delete;

public sealed record DeleteAppRoleCommandRequest(
    Guid Id) : IRequest<IResult>;
