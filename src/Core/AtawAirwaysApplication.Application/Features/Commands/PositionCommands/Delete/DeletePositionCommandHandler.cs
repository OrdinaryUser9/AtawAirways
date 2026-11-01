using AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Delete;

internal class DeletePositionCommandHandler(
    IPositionReadRepository positionReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeletePositionCommandHandler> logger) : IRequestHandler<DeletePositionCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeletePositionCommandRequest request, CancellationToken cancellationToken)
    {
        Position? position = await positionReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (position is null)
        {
            logger.LogWarning("Position deletion failed: Position with ID {PositionId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        position.IsDeleted = true;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully soft-deleted position {PositionId}.", position.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
