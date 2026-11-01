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

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Update;

internal class UpdateAirportCommandHandler(IAirportReadRepository airportReadRepository,
    IUnitOfWork unitOfWork) 
    : IRequestHandler<UpdateAirportCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdateAirportCommandRequest request, CancellationToken cancellationToken)
    {
        Airport? airport = await airportReadRepository.GetByIdAsync(request.AirportId, cancellationToken);

        if (airport is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            airport.Name = request.Name;
            airport.City = request.City;
            airport.CountryCode = request.CountryCode.ToUpperInvariant();
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
