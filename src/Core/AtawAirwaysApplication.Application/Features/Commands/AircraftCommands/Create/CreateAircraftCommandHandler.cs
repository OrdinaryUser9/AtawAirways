using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AircraftCommands.Create;

public class CreateAircraftCommandHandler(IAircraftReadRepository aircraftReadRepository,
    IAircraftWriteRepository aircraftWriteRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAircraftCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateAircraftCommandRequest request, CancellationToken cancellationToken)
    {
        if (!aircraftReadRepository.AircraftExistsByRegistrationNumber(request.RegistrationNumber))
            return new ErrorResult(HttpStatusCode.BadRequest);

        Aircraft aircraft = new()
        {
            RegistrationNumber = request.RegistrationNumber,
            Model = request.Model,
            Manufacturer = request.Manufacturer,
            ManufactureYear = request.ManufactureYear,
            IssuerCountry = request.IssuerCountry,
            PassengerCapacity = request.PassengerCapacity,
            TankCapacity = request.TankCapacity
        };

        await aircraftWriteRepository.AddAsync(aircraft, cancellationToken);

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
