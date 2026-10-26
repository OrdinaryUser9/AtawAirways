using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ForgotPassword;

internal class ForgotPasswordAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IEmailService emailService)
    : IRequestHandler<ForgotPasswordAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(ForgotPasswordAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetAppUserByEmailWithRolesAsync(request.Email, cancellationToken);

        if (findUser is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            findUser.PasswordResetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            findUser.PasswordResetExpiration = DateTime.UtcNow.AddHours(1);
        }

        // URGENT - IMPLEMENT THIS || LOGGER IS ALSO AN OPTION
        // string resetlink = $"https://yourfrontend.com/reset-password?email={findUser.email}&token={user.passwordresettoken}";
        string resetLink = $"Email = {findUser.Email} || Reset Token = {findUser.PasswordResetToken}";
        
        string emailBody = $"<h1>password reset</h1><p>click <a href='{resetLink}'>here</a> to reset your password. this link expires in 1 hour.</p>";

        await emailService.SendEmail(findUser.Email, 
            "reset your password - Ataw Airways", 
            emailBody, 
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
