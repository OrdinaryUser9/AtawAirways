using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.RemoveRole;

internal class RemoveRoleFromUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IAppRoleReadRepository appRoleReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<RemoveRoleFromUserCommandHandler> logger)
    : IRequestHandler<RemoveRoleFromUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(RemoveRoleFromUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? user = await appUserReadRepository
            .GetAppUserByIdWithRolesAsync(request.UserId, cancellationToken);

        if (user is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        AppRole? role = await appRoleReadRepository
            .GetByIdAsync(request.RoleId, cancellationToken);

        if (role is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        user.AppRoles ??= [];

        if (!user.AppRoles.Contains(role))
            return new ErrorResult(HttpStatusCode.NotFound);

        user.AppRoles.Remove(role);
        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully removed role {RoleName} (ID: {RoleId}) from user {UserId}.",
            role.Name, role.Id, user.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
