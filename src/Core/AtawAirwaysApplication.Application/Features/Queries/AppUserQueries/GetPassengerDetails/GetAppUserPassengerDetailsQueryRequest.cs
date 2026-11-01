using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetPassengerDetails;

public sealed record GetAppUserPassengerDetailsQueryRequest
    (Guid UserId) : IRequest<IDataResult<GetAppUserPassengerDetailsQueryResponse>>;