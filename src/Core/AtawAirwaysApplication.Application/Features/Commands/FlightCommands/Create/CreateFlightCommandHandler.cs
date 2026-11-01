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

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Create;

internal class CreateFlightCommandHandler(
    IFlightWriteRepository flightWriteRepository,
    IAircraftReadRepository aircraftReadRepository,
    IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateFlightCommandHandler> logger) : IRequestHandler<CreateFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateFlightCommandRequest request, CancellationToken cancellationToken)
    {
        bool aircraftExists = await aircraftReadRepository.ExistsByIdAsync(request.AircraftId, cancellationToken);
        if (!aircraftExists)
        {
            logger.LogWarning("Flight creation failed: Aircraft with ID {AircraftId} was not found.", request.AircraftId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool fromAirportExists = await airportReadRepository.ExistsByIdAsync(request.FromAirportId, cancellationToken);
        if (!fromAirportExists)
        {
            logger.LogWarning("Flight creation failed: Departure airport with ID {AirportId} was not found.", request.FromAirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool toAirportExists = await airportReadRepository.ExistsByIdAsync(request.ToAirportId, cancellationToken);
        if (!toAirportExists)
        {
            logger.LogWarning("Flight creation failed: Arrival airport with ID {AirportId} was not found.", request.ToAirportId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        Flight flight = new()
        {
            FlightTime = request.FlightTime,
            FlightDuration = request.FlightDuration,
            AircraftId = request.AircraftId,
            FromAirportId = request.FromAirportId,
            ToAirportId = request.ToAirportId
        };

        await flightWriteRepository.AddAsync(flight, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully created flight {FlightId} from Airport {FromAirport} to Airport {ToAirport}.",
            flight.Id, flight.FromAirportId, flight.ToAirportId);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
