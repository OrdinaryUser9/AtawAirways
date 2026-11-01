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

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetProfile;

internal class GetAppUserProfileQueryHandler(IAppUserReadRepository appUserReadRepository)
    : IRequestHandler<GetAppUserProfileQueryRequest, IDataResult<GetAppUserProfileQueryResponse>>
{
    public async Task<IDataResult<GetAppUserProfileQueryResponse>> Handle(GetAppUserProfileQueryRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository
            .GetAppUserByIdWithRolesAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorDataResult<GetAppUserProfileQueryResponse>(HttpStatusCode.NotFound);

        List<string> userRoles = findUser.AppRoles
            .Select(x => x.Name).ToList();

        GetAppUserProfileQueryResponse response = new(
            Id: findUser.Id,
            Username: findUser.Username,
            Email: findUser.Email,
            FirstName: findUser.FirstName,
            LastName: findUser.LastName,
            PassengerId: findUser.PassengerId,
            Roles: userRoles);

        return new SuccessDataResult<GetAppUserProfileQueryResponse>(response, HttpStatusCode.OK);
    }
}
