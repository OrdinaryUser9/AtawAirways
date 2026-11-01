using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.ChangeFlight;

public sealed record ChangeBookingFlightCommandRequest(
    Guid Id,
    Guid NewFlightId) : IRequest<IResult>;
