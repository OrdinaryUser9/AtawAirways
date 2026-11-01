using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Utilities.PaginationHelper;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetList;

internal class GetAppUserListQueryHandler(IAppUserReadRepository appUserReadRepository)
    : IRequestHandler<GetAppUserListQueryRequest, IDataResult<PagedList<GetAppUserListQueryResponse>>>
{
    public async Task<IDataResult<PagedList<GetAppUserListQueryResponse>>> Handle(GetAppUserListQueryRequest request, CancellationToken cancellationToken)
    {
        IQueryable<AppUser> query = appUserReadRepository
            .GetQueryable(tracking: false);

        // Search Filter - may be reimplemented
        if(!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            string term = request.SearchTerm.Trim().ToLower();

            query = query.Where(x =>
            x.Username.ToLower().Contains(term) ||
            x.Email.ToLower().Contains(term) ||
            (x.FirstName != null && x.FirstName.ToLower().Contains(term)) ||
            (x.LastName != null && x.LastName.ToLower().Contains(term)));
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<GetAppUserListQueryResponse> users = await query
            .OrderByDescending(x => x.CreatedDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new GetAppUserListQueryResponse(
                Id: u.Id,
                Username: u.Username,
                Email: u.Email,
                FirstName: u.FirstName,
                LastName: u.LastName,
                PassengerId: u.PassengerId,
                Roles: u.AppRoles
                    .Select(r => r.Name).ToList()))
            .ToListAsync(cancellationToken); 

        PagedList<GetAppUserListQueryResponse> response = new(
            items: users,
            count: totalCount,
            pageNumber: request.PageNumber,
            pageSize: request.PageSize);

        return new SuccessDataResult<PagedList<GetAppUserListQueryResponse>>(response, HttpStatusCode.OK);
    }
}
