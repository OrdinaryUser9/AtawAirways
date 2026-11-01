using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetById;

public sealed record GetAppUserByIdQueryRequest
    (Guid UserId) : IRequest<IDataResult<GetAppUserByIdQueryResponse>>;
