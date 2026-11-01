using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Delete;

internal sealed class DeleteAirportCommandHandler(IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteAirportCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteAirportCommandRequest request, CancellationToken cancellationToken)
    {
        Airport? airport = await airportReadRepository.GetByIdAsync(request.Id, cancellationToken);

        if (airport is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            airport.IsDeleted = true;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
