using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetList;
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

namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.GetAll;

internal class GetAllAircraftsQueryHandler(IAircraftReadRepository aircraftReadRepository)
    : IRequestHandler<GetAllAircraftsQueryRequest, IDataResult<PagedList<GetAllAircraftsQueryResponse>>>
{
    public async Task<IDataResult<PagedList<GetAllAircraftsQueryResponse>>> Handle(GetAllAircraftsQueryRequest request, CancellationToken cancellationToken)
    {
        IQueryable<Aircraft> query = aircraftReadRepository
            .GetQueryable(tracking: false);

        // Search Filter - may be reimplemented
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            string term = request.SearchTerm.Trim().ToLower();

            query = query.Where(x =>
            x.RegistrationNumber.ToLower().Contains(term));
        }

        int totalCount = await query.CountAsync(cancellationToken);

        List<GetAllAircraftsQueryResponse> aircrafts = await query
            .OrderByDescending(x => x.CreatedDate)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new GetAllAircraftsQueryResponse(
                Id: a.Id,
                RegistrationNumber: a.RegistrationNumber,
                Model: a.Model,
                Manufacturer: a.Manufacturer,
                ManufactureYear: a.ManufactureYear,
                IssuerCountry: a.IssuerCountry,
                PassengerCapacity: a.PassengerCapacity,
                TankCapacity: a.TankCapacity))
            .ToListAsync(cancellationToken);

        PagedList<GetAllAircraftsQueryResponse> response = new(
            items: aircrafts,
            count: totalCount,
            pageNumber: request.PageNumber,
            pageSize: request.PageSize);

        return new SuccessDataResult<PagedList<GetAllAircraftsQueryResponse>>(response, HttpStatusCode.OK);
    }
}
