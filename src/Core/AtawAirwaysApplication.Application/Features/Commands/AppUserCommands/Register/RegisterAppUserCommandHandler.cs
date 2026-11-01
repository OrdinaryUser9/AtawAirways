using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangeEmail;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Application.Utilities.Security.Hashing;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Register;

internal class ChangeEmailAppUserCommandHandler(
    IAppUserReadRepository appUserReadRepository,
    IEmailService emailService,
    IUnitOfWork unitOfWork,
    ILogger<ChangeEmailAppUserCommandHandler> logger) : IRequestHandler<ChangeEmailAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(ChangeEmailAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (findUser is null)
        {
            logger.LogWarning("Email change failed: AppUser with ID {UserId} was not found.", request.UserId);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        string normalizedNewEmail = request.NewEmail.Trim().ToLowerInvariant();

        bool isEmailUnique = await appUserReadRepository.IsEmailUniqueAsync(normalizedNewEmail, request.UserId, cancellationToken);
        if (!isEmailUnique)
        {
            logger.LogWarning("Email change failed: Email {NewEmail} is already taken by another user.", normalizedNewEmail);
            return new ErrorResult(HttpStatusCode.Conflict);
        }

        string previousEmail = findUser.Email;
        findUser.Email = normalizedNewEmail;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully changed email for AppUser {UserId} from {OldEmail} to {NewEmail}.",
            findUser.Id, previousEmail, findUser.Email);

        try
        {
            await emailService.SendEmail(
                findUser.Email,
                "Your email address was changed - Ataw Airways",
                $"<h1>Email Address Updated</h1><p>Your email address for Ataw Airways has been successfully updated to <strong>{findUser.Email}</strong>.</p>",
                cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Failed to send email change confirmation email. UserId: {UserId}, Email: {Email}",
                findUser.Id,
                findUser.Email);
        }

        return new SuccessResult(HttpStatusCode.OK);
    }
}
