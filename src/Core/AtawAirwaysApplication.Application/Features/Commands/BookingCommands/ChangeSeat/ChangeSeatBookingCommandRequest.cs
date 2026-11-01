using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeSeat;

public sealed record ChangeBookingSeatCommandRequest(
    Guid Id,
    string NewSeat) : IRequest<IResult>;
