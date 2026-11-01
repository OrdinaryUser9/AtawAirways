using AtawAirwaysApplication.Application.Utilities.PaginationHelper;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.GetAll;

public sealed record GetAllAircraftsQueryRequest
    (int PageNumber,
    int PageSize,
    string? SearchTerm = null) : IRequest<IDataResult<PagedList<GetAllAircraftsQueryResponse>>>;
