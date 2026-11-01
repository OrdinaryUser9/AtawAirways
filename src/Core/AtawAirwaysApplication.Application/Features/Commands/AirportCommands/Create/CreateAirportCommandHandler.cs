using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AirportCommands.Create;

internal class CreateAirportCommandHandler(IAirportWriteRepository airportWriteRepository,
    IUnitOfWork unitOfWork) 
    : IRequestHandler<CreateAirportCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateAirportCommandRequest request, CancellationToken cancellationToken)
    {
        Airport airport = new()
        {
            Name = request.Name,
            City = request.City,
            CountryCode = request.CountryCode.ToUpperInvariant()
        };

        await airportWriteRepository.AddAsync(airport, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);
        
        return new SuccessResult(HttpStatusCode.Created);
    }
}
