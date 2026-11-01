using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.Get;

internal class GetAircraftByIdQueryHandler(IAircraftReadRepository aircraftReadRepository)
    : IRequestHandler<GetAircraftByIdQueryRequest, IDataResult<GetAircraftByIdQueryResponse>>
{
    public async Task<IDataResult<GetAircraftByIdQueryResponse>> Handle(GetAircraftByIdQueryRequest request, CancellationToken cancellationToken)
    {
        Aircraft? findAircraft = await aircraftReadRepository.GetByIdAsync(request.AircraftId, cancellationToken);

        if (findAircraft is null)
            return new ErrorDataResult<GetAircraftByIdQueryResponse>(HttpStatusCode.NotFound);

        GetAircraftByIdQueryResponse response = new(
            Id: findAircraft.Id,
            RegistrationNumber: findAircraft.RegistrationNumber,
            Model: findAircraft.Model,
            Manufacturer: findAircraft.Manufacturer,
            ManufactureYear: findAircraft.ManufactureYear,
            IssuerCountry: findAircraft.IssuerCountry,
            PassengerCapacity: findAircraft.PassengerCapacity,
            TankCapacity: findAircraft.TankCapacity);

        return new SuccessDataResult<GetAircraftByIdQueryResponse>(response, HttpStatusCode.NotFound);
    }
}
