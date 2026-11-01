using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetProfile;

public sealed record GetAppUserProfileQueryRequest
    (Guid UserId) : IRequest<IDataResult<GetAppUserProfileQueryResponse>>;
