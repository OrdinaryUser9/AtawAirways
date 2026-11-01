using AtawAirwaysApplication.Application.Utilities.PaginationHelper;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetList;

public sealed record GetAppUserListQueryRequest
    (int PageNumber,
    int PageSize,
    string? SearchTerm = null)
    : IRequest<IDataResult<PagedList<GetAppUserListQueryResponse>>>;
