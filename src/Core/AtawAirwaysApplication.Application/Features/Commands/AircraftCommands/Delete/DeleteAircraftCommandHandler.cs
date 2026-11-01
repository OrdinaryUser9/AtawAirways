using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Delete;

internal class DeleteAircraftCommandHandler(IAircraftReadRepository aircraftReadRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAircraftCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteAircraftCommandRequest request, CancellationToken cancellationToken)
    {
        Aircraft? findAircraft = await aircraftReadRepository.GetByIdAsync(request.AircraftId, cancellationToken);

        if (findAircraft is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findAircraft.IsDeleted = true;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
