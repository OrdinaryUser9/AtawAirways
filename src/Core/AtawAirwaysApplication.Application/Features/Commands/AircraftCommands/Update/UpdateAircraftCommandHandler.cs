using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Update;

internal class UpdateAircraftCommandHandler(IAircraftReadRepository aircraftReadRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAircraftCommandRequest, IResult>
{
    public async Task<IResult> Handle(UpdateAircraftCommandRequest request, CancellationToken cancellationToken)
    {
        Aircraft? findAircraft = await aircraftReadRepository.GetByIdAsync(request.AircraftId, cancellationToken);

        if (findAircraft is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findAircraft.RegistrationNumber = request.RegistrationNumber;
            findAircraft.Model = request.Model;
            findAircraft.Manufacturer = request.Manufacturer;
            findAircraft.ManufactureYear = request.ManufactureYear;
            findAircraft.IssuerCountry = request.IssuerCountry;
            findAircraft.PassengerCapacity = request.PassengerCapacity;
            findAircraft.TankCapacity = request.TankCapacity;
            findAircraft.Model = request.Model;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
