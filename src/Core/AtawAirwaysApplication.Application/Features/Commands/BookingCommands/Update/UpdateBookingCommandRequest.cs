using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Update;

public sealed record UpdateBookingCommandRequest(
    Guid Id,
    string Seat,
    TravelClass TravelClass,
    Guid PassengerId,
    Guid FlightId) : IRequest<IResult>;
