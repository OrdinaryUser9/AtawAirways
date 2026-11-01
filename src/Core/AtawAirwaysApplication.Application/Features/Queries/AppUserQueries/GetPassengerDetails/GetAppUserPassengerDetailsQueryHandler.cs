using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.DTOs;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetPassengerDetails;

internal class GetAppUserPassengerDetailsQueryHandler(IAppUserReadRepository appUserReadRepository)
    : IRequestHandler<GetAppUserPassengerDetailsQueryRequest, IDataResult<GetAppUserPassengerDetailsQueryResponse>>
{
    public async Task<IDataResult<GetAppUserPassengerDetailsQueryResponse>> Handle(GetAppUserPassengerDetailsQueryRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository
            .GetAppUserByIdWithPassengerDetailsAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorDataResult<GetAppUserPassengerDetailsQueryResponse>(HttpStatusCode.NotFound);

        PassengerDetailsDto? passengerDto = null;
        if(findUser.Passenger is not null)
        {
            passengerDto = new PassengerDetailsDto
            {
                PassportId = findUser.Passenger.Id,
                Gender = findUser.Passenger.Gender,
                PassportNumber = findUser.Passenger.PassportNumber,
                PassportIssuerCountry = findUser.Passenger.PassportIssuerCountry,
                PassportExpirationDate = findUser.Passenger.PassportExpirationDate,
                DateOfBirth = findUser.Passenger.DateOfBirth,
                PhoneNumber = findUser.Passenger.PhoneNumber
            };
        }

        GetAppUserPassengerDetailsQueryResponse response = new(
            Id: findUser.Id,
            Username: findUser.Username,
            Email: findUser.Email,
            FirstName: findUser.FirstName,
            LastName: findUser.LastName,
            Passenger: passengerDto);

        return new SuccessDataResult<GetAppUserPassengerDetailsQueryResponse>(response, HttpStatusCode.OK);
    }
}
