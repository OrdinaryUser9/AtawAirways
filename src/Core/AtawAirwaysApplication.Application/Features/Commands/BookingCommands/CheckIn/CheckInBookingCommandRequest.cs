using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.BookingCommands.CheckIn;

public sealed record CheckInBookingCommandRequest(
    Guid Id) : IRequest<IResult>;
