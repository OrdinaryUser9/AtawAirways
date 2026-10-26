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

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ResetPassword;

internal class ResetPasswordAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetPasswordAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(ResetPasswordAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetAppUserByEmailWithRolesAsync(request.Email, cancellationToken);

        if (findUser is null
            || request.ResetToken != findUser.PasswordResetToken
            || findUser.PasswordResetExpiration <= DateTime.UtcNow)
            return new ErrorResult(HttpStatusCode.BadRequest);

        HashingHelper.CreatePasswordHash(request.NewPassword, out byte[] passwordHash, out byte[] passwordSalt);

        {
            findUser.PasswordHash = passwordHash;
            findUser.PasswordSalt = passwordSalt;

            findUser.PasswordResetToken = null;
            findUser.PasswordResetExpiration = null;

            findUser.RefreshToken = null;
            findUser.RefreshTokenExpiration = null;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
