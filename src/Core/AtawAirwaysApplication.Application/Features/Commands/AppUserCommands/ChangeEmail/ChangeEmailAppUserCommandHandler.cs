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

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangeEmail;

internal class ChangeEmailAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeEmailAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(ChangeEmailAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        if (!appUserReadRepository.AppUserExistsByEmail(request.NewEmail))
            return new ErrorResult(HttpStatusCode.BadRequest, "Email already in use");

        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId);

        if (findUser is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findUser.Email = request.NewEmail;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        await emailService.SendEmail(findUser.Email,
            "Your email address was changed - Ataw Airways",
            "<h1>TEXT</h1>",
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
