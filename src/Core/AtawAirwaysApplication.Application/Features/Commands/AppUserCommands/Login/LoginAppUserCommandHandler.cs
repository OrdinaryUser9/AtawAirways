using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.DTOs;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Application.Utilities.Security.Hashing;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Login;

internal sealed class LoginAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    ITokenProvider tokenProvider,
    IConfiguration configuration,
    IUnitOfWork unitOfWork) :
    IRequestHandler<LoginAppUserCommandRequest, IDataResult<LoginAppUserCommandResponse>>
{
    public async Task<IDataResult<LoginAppUserCommandResponse>> Handle(LoginAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository
            .GetAppUserByEmailWithRolesAsync(request.Email, cancellationToken);

        if (findUser == null)
            return new ErrorDataResult<LoginAppUserCommandResponse>(HttpStatusCode.NotFound);

        if(!HashingHelper.VerifyPasswordHash(request.Password, findUser.PasswordHash, findUser.PasswordSalt)
            || findUser.IsActive == false)
            return new ErrorDataResult<LoginAppUserCommandResponse>(HttpStatusCode.Unauthorized);

        List<string> userRoles = findUser.AppRoles.Select(x => x.Name).ToList();

        if (userRoles.Count == 0)
            userRoles.Add("User");

        TokenDto token = tokenProvider.CreateToken(
            findUser,
            userRoles, 
            Convert.ToInt32(configuration["Jwt:AccessTokenExpiration"]));

        {
            findUser.RefreshToken = token.RefreshToken;
            findUser.RefreshTokenExpiration = DateTime.UtcNow.AddMonths(
                Convert.ToInt32(configuration["Jwt:RefreshTokenExpiration"]));
        }

        LoginAppUserCommandResponse response = new(
                AccessToken: token.AccessToken,
                RefreshToken: token.RefreshToken,
                ExpirationDate: token.AccessTokenExpiration
            );

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessDataResult<LoginAppUserCommandResponse>(response, HttpStatusCode.OK);
    }
}
