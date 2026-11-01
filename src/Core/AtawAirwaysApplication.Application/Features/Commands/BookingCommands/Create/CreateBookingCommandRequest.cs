using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.Create;

public sealed record CreateBookingCommandRequest(
    string Seat,
    TravelClass TravelClass,
    Guid PassengerId,
    Guid FlightId) : IRequest<IResult>;
