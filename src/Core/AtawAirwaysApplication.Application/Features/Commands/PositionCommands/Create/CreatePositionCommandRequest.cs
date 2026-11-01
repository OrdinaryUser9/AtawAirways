using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Create;

public sealed record CreatePositionCommandRequest(
    string Name) : IRequest<IResult>;
