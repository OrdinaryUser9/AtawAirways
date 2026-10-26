using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.DTOs;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.RefreshToken;

internal class RefreshTokenAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    ITokenProvider tokenProvider,
    IConfiguration configuration,
    IUnitOfWork unitOfWork) :
    IRequestHandler<RefreshTokenAppUserCommandRequest, IDataResult<RefreshTokenAppUserCommandResponse>>
{
    public async Task<IDataResult<RefreshTokenAppUserCommandResponse>> Handle(RefreshTokenAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository
            .GetAppUserByRefreshTokenWithRolesAsync(request.RefreshToken, cancellationToken);

        if (findUser == null)
            return new ErrorDataResult<RefreshTokenAppUserCommandResponse>(HttpStatusCode.NotFound);

        if (findUser.RefreshTokenExpiration == null
            || findUser.RefreshTokenExpiration <= DateTime.UtcNow
            || findUser.IsActive != false)
            return new ErrorDataResult<RefreshTokenAppUserCommandResponse>(HttpStatusCode.Unauthorized);

        List<string> userRoles = findUser.AppRoles.Select(x => x.Name).ToList();

        if (userRoles.Count == 0)
            userRoles.Add("User");

        TokenDto token = tokenProvider.CreateToken(
            findUser,
            userRoles,
            Convert.ToInt32(configuration["Jwt:AccessTokenExpiration"]));

        findUser.RefreshToken = token.RefreshToken;

        // no strict refresh token expiration, but you can set it if you want

        //findUser.RefreshTokenExpiration = DateTime.UtcNow.AddDays(
        //    Convert.ToInt32(configuration["Jwt:RefreshTokenExpiration"]));

        await unitOfWork.SaveAsync(cancellationToken);

        RefreshTokenAppUserCommandResponse response = new(
        
            AccessToken: token.AccessToken,
            RefreshToken: token.RefreshToken,
            ExpirationDate: token.AccessTokenExpiration
        );

        return new SuccessDataResult<RefreshTokenAppUserCommandResponse>(response, HttpStatusCode.OK);
    }
}
