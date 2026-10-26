using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.DeleteAccount;

internal class DeleteAccountAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAccountAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteAccountAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findUser.IsDeleted = true;
            findUser.RefreshToken = null;
            findUser.RefreshTokenExpiration = null;
        }

        await unitOfWork.SaveAsync(cancellationToken);
        
        await emailService.SendEmail(findUser.Email,
            "Your account was deleted - Ataw Airways",
            "<h1>TEXT</h1>",
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
