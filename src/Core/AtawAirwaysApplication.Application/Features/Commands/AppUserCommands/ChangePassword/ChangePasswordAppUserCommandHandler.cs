using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Application.Utilities.Security.Hashing;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ChangePassword;

internal class ChangePasswordAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IUnitOfWork unitOfWork,
    IEmailService emailService) 
    : IRequestHandler<ChangePasswordAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(ChangePasswordAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (findUser == null)
            return new ErrorResult(HttpStatusCode.NotFound);

        if (!HashingHelper.VerifyPasswordHash(request.CurrentPassword, findUser.PasswordHash, findUser.PasswordSalt))
            return new ErrorResult(HttpStatusCode.BadRequest);

        HashingHelper.CreatePasswordHash(request.NewPassword, out byte[] passwordHash, out byte[] passwordSalt);

        {
            findUser.PasswordHash = passwordHash;
            findUser.PasswordSalt = passwordSalt;

            findUser.RefreshToken = null;
            findUser.RefreshTokenExpiration = null;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        await emailService.SendEmail(
            findUser.Email, 
            "Password was changed - Ataw Airways", 
            "<h1>TEXT</h1>", 
            cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
