using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.CheckEmailAvailability;

internal class CheckEmailAvailabilityQueryHandler(IAppUserReadRepository appUserReadRepository)
    : IRequestHandler<CheckEmailAvailabilityQueryRequest, IDataResult<CheckEmailAvailabilityQueryResponse>>
{
    public async Task<IDataResult<CheckEmailAvailabilityQueryResponse>> Handle(CheckEmailAvailabilityQueryRequest request, CancellationToken cancellationToken)
    {
        bool userExists = await appUserReadRepository
            .AppUserExistsByEmailAsync(request.Email, cancellationToken);

        CheckEmailAvailabilityQueryResponse response = new(
            IsAvailable: !userExists);

        return new SuccessDataResult<CheckEmailAvailabilityQueryResponse>(response, HttpStatusCode.OK);
    }
}
