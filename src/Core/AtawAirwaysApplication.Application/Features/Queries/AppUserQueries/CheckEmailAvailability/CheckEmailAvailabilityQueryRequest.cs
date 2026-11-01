using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.CheckEmailAvailability;

public sealed record CheckEmailAvailabilityQueryRequest
    (string Email) : IRequest<IDataResult<CheckEmailAvailabilityQueryResponse>>;
