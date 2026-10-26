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

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.VerifyEmail;

internal class VerifyEmailAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyEmailAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(VerifyEmailAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId);

        if (findUser is null)
            return new ErrorResult(HttpStatusCode.NotFound);


        string emailBody = $"<h1>{request.Token}</h1>";

        await emailService.SendEmail(findUser.Email,
            "Verify your email address - Ataw Airways",
            emailBody,
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
