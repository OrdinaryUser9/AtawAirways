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

namespace AtawAirwaysApplication.Application.Features.Commands.FlightCommands.Delete;

internal class DeleteFlightCommandHandler(
    IFlightReadRepository flightReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeleteFlightCommandHandler> logger) : IRequestHandler<DeleteFlightCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteFlightCommandRequest request, CancellationToken cancellationToken)
    {
        Flight? flight = await flightReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (flight is null)
        {
            logger.LogWarning("Flight deletion failed: Flight with ID {FlightId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        flight.IsDeleted = true;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully soft-deleted flight {FlightId}.", flight.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
