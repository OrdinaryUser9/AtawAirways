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

namespace AtawAirwaysApplication.Application.Features.Commands.PositionCommands.Create;

internal class CreatePositionCommandHandler(
    IPositionReadRepository positionReadRepository,
    IPositionWriteRepository positionWriteRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreatePositionCommandHandler> logger) : IRequestHandler<CreatePositionCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreatePositionCommandRequest request, CancellationToken cancellationToken)
    {
        string normalizedName = request.Name.Trim();

        bool isUnique = await positionReadRepository.IsNameUniqueAsync(normalizedName, null, cancellationToken);
        if (!isUnique)
        {
            logger.LogWarning("Position creation failed: Position name {Name} already exists.", normalizedName);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        Position position = new()
        {
            Name = normalizedName
        };

        await positionWriteRepository.AddAsync(position, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully created position {PositionId} ({Name}).", position.Id, position.Name);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
