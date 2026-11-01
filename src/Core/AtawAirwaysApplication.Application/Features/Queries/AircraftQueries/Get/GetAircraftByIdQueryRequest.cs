using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.Get;

public sealed record GetAircraftByIdQueryRequest
    (Guid AircraftId) : IRequest<IDataResult<GetAircraftByIdQueryResponse>>;
