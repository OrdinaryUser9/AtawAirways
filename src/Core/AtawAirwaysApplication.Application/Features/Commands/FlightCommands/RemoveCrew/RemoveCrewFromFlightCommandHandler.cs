using AtawAirwaysApplication.Application.Abstractions.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.RemoveCrew;

internal class RemoveCrewFromFlightCommandHandler(
    ICrewMemberReadRepository crewMemberReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<RemoveCrewFromFlightCommandHandler> logger) : IRequestHandler<RemoveCrewFromFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(RemoveCrewFromFlightCommandRequest request, CancellationToken cancellationToken)
    {
        CrewMember? crewMember = await crewMemberReadRepository
            .GetQueryable(tracking: true) // redundant 
            .FirstOrDefaultAsync(cm => cm.FlightId == request.FlightId && cm.WorkerId == request.WorkerId, cancellationToken);

        if (crewMember is null)
        {
            logger.LogWarning("Crew removal failed: Worker {WorkerId} is not assigned to flight {FlightId}.",
                request.WorkerId, request.FlightId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        crewMember.IsDeleted = true;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully removed worker {WorkerId} from flight {FlightId}.",
            request.WorkerId, request.FlightId);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
