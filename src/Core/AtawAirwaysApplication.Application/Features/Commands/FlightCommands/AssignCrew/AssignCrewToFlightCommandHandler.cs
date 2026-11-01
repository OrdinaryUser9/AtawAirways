using AtawAirwaysApplication.Application.Abstractions.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.AssignCrew;

internal class AssignCrewToFlightCommandHandler(
    IFlightReadRepository flightReadRepository,
    IWorkerReadRepository workerReadRepository,
    ICrewMemberWriteRepository crewMemberWriteRepository,
    IUnitOfWork unitOfWork,
    ILogger<AssignCrewToFlightCommandHandler> logger) : IRequestHandler<AssignCrewToFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(AssignCrewToFlightCommandRequest request, CancellationToken cancellationToken)
    {
        bool flightExists = await flightReadRepository.ExistsByIdAsync(request.FlightId, cancellationToken);
        if (!flightExists)
        {
            logger.LogWarning("Crew assignment failed: Flight with ID {FlightId} was not found.", request.FlightId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        bool workerExists = await workerReadRepository.ExistsByIdAsync(request.WorkerId, cancellationToken);
        if (!workerExists)
        {
            logger.LogWarning("Crew assignment failed: Worker with ID {WorkerId} was not found.", request.WorkerId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        CrewMember crewMember = new()
        {
            FlightId = request.FlightId,
            WorkerId = request.WorkerId,
            CrewPosition = request.CrewPosition
        };

        await crewMemberWriteRepository.AddAsync(crewMember, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully assigned worker {WorkerId} to flight {FlightId} as {CrewPosition}.",
            request.WorkerId, request.FlightId, request.CrewPosition);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
