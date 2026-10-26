using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Application.Utilities.Security.Hashing;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Register;

internal sealed class RegisterAppUserCommandHandler(IAppUserWriteRepository appUserWriteRepository,
    IAppUserReadRepository appUserReadRepository,
    IAppRoleReadRepository appRoleReadRepository,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    IConfiguration configuration) :
    IRequestHandler<RegisterAppUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(RegisterAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        if(await appUserReadRepository
            .AppUserExistsByEmailAsync(request.Email, cancellationToken))
            return new ErrorResult(
                HttpStatusCode.Conflict,
                "Email is already registered.");

        if(await appUserReadRepository
            .AppUserExistsByUsernameAsync(request.Username, cancellationToken))
            return new ErrorResult(
                HttpStatusCode.Conflict, 
                "Username is already taken.");

        byte[] passwordHash, passwordSalt;

        HashingHelper.CreatePasswordHash(request.Password, out passwordHash, out passwordSalt);

        AppUser user = new()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt
        };

        AppRole? defaultRole = await appRoleReadRepository
            .GetAppRoleByNameAsync(configuration["DefaultRoleName"] ?? "User", cancellationToken);


        if (defaultRole is null)
            return new ErrorResult(
                HttpStatusCode.InternalServerError,
                "Server problem: Default role was not found");

        user.AppRoles.Add(defaultRole);

        await appUserWriteRepository.AddAsync(user, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        await emailService.SendEmail(request.Email, 
            "Explore the world's best places with us - Ataw Airways",
            "<h1>TEXT</h1>",
            cancellationToken);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
