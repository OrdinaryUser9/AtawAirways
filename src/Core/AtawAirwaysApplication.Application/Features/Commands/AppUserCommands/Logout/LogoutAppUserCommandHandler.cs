using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Logout;

internal sealed class LogoutAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IUnitOfWork unitOfWork) :
    IRequestHandler<LogoutAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(LogoutAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser user = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (user == null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            user.RefreshToken = null;
            user.RefreshTokenExpiration = null;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
