using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetById;

internal class GetAppUserByIdQueryHandler(IAppUserReadRepository appUserReadRepository)
    : IRequestHandler<GetAppUserByIdQueryRequest, IDataResult<GetAppUserByIdQueryResponse>>
{
    public async Task<IDataResult<GetAppUserByIdQueryResponse>> Handle(GetAppUserByIdQueryRequest request, CancellationToken cancellationToken)
    {
        /*
        AppUser? findUser = await appUserReadRepository
            .GetAppUserByIdWithRolesAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorDataResult<GetAppUserByIdQueryResponse>(HttpStatusCode.NotFound);

        GetAppUserByIdQueryResponse response = new(
            Id: findUser.Id,
            Username: findUser.Username,
            Email: findUser.Email,
            FirstName: findUser.FirstName,
            LastName: findUser.LastName,
            IsActive: findUser.IsActive,
            IsDeleted: findUser.IsDeleted,
            PassengerId: findUser.PassengerId,
            Roles: findUser.AppRoles.Select(x => x.Name).ToList(),
            CreatedDate: findUser.CreatedDate,
            UpdatedDate: findUser.UpdatedDate);

        return new SuccessDataResult<GetAppUserByIdQueryResponse>(response, HttpStatusCode.OK);
        */

        GetAppUserByIdQueryResponse? response = await appUserReadRepository
            .GetQueryable(x => x.Id == request.UserId)
            .Select(u => new GetAppUserByIdQueryResponse(
                Id: u.Id,
                Username: u.Username,
                Email: u.Email,
                FirstName: u.FirstName,
                LastName: u.LastName,
                IsActive: u.IsActive,
                IsDeleted: u.IsDeleted,
                PassengerId: u.PassengerId,
                Roles: u.AppRoles.Select(r => r.Name).ToList(),
                CreatedDate: u.CreatedDate,
                UpdatedDate: u.UpdatedDate
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
            return new ErrorDataResult<GetAppUserByIdQueryResponse>(HttpStatusCode.NotFound);

        return new SuccessDataResult<GetAppUserByIdQueryResponse>(response, HttpStatusCode.OK);
    }
}
