using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.PassengerCommands.Delete;

internal class DeletePassengerCommandHandler(
    IPassengerReadRepository passengerReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeletePassengerCommandHandler> logger) : IRequestHandler<DeletePassengerCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeletePassengerCommandRequest request, CancellationToken cancellationToken)
    {
        Passenger? passenger = await passengerReadRepository.GetByIdAsync(request.Id, cancellationToken);

        if (passenger is null)
        {
            logger.LogWarning("Passenger deletion failed: Passenger with ID {PassengerId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        passenger.IsDeleted = true;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully soft-deleted passenger {PassengerId}.", passenger.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
