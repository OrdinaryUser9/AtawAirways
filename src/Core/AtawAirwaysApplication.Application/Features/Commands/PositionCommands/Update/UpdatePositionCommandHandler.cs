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

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Update;

internal class UpdatePositionCommandHandler(
    IPositionReadRepository positionReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<UpdatePositionCommandHandler> logger) : IRequestHandler<UpdatePositionCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdatePositionCommandRequest request, CancellationToken cancellationToken)
    {
        Position? position = await positionReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (position is null)
        {
            logger.LogWarning("Position update failed: Position with ID {PositionId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        string normalizedName = request.Name.Trim();

        bool isUnique = await positionReadRepository.IsNameUniqueAsync(normalizedName, request.Id, cancellationToken);
        if (!isUnique)
        {
            logger.LogWarning("Position update failed: Position name {Name} is already taken by another position.", normalizedName);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        position.Name = normalizedName;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully updated position {PositionId}.", position.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
