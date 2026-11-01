using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Update;

internal class UpdateFlightCommandHandler(
    IFlightReadRepository flightReadRepository,
    IAircraftReadRepository aircraftReadRepository,
    IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdateFlightCommandHandler> logger) : IRequestHandler<UpdateFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdateFlightCommandRequest request, CancellationToken cancellationToken)
    {
        Flight? flight = await flightReadRepository.GetByIdAsync(request.Id, cancellationToken);

        if (flight is null)
        {
            logger.LogWarning("Flight update failed: Flight with ID {FlightId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool aircraftExists = await aircraftReadRepository.ExistsByIdAsync(request.AircraftId, cancellationToken);
        if (!aircraftExists)
        {
            logger.LogWarning("Flight update failed: Aircraft with ID {AircraftId} was not found.", request.AircraftId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool fromAirportExists = await airportReadRepository.ExistsByIdAsync(request.FromAirportId, cancellationToken);
        if (!fromAirportExists)
        {
            logger.LogWarning("Flight update failed: Departure airport with ID {AirportId} was not found.", request.FromAirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool toAirportExists = await airportReadRepository.ExistsByIdAsync(request.ToAirportId, cancellationToken);
        if (!toAirportExists)
        {
            logger.LogWarning("Flight update failed: Arrival airport with ID {AirportId} was not found.", request.ToAirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        {
            flight.FlightTime = request.FlightTime;
            flight.FlightDuration = request.FlightDuration;
            flight.AircraftId = request.AircraftId;
            flight.FromAirportId = request.FromAirportId;
            flight.ToAirportId = request.ToAirportId;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully updated flight {FlightId}.", flight.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
