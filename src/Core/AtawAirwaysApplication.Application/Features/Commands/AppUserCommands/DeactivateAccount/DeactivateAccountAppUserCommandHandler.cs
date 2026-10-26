using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.DeactivateAccount;

internal class DeactivateAccountAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeactivateAccountAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeactivateAccountAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findUser.IsActive = false;
            findUser.RefreshToken = null;
            findUser.RefreshTokenExpiration = null;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        await emailService.SendEmail(findUser.Email,
            "Your account was deactivated - Ataw Airways",
            "<h1>TEXT</h1>",
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
