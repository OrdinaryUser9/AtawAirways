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

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.AssignRole;

internal class AssignRoleToUserCommandHandler(
    IAppUserReadRepository appUserReadRepository,
    IAppRoleReadRepository appRoleReadRepository,
    IUnitOfWork unitOfWork
    ILogger<AssignRoleToUserCommandHandler> logger) : IRequestHandler<AssignRoleToUserCommandRequest, IResult>
{
    public async Task<IResult> Handle(AssignRoleToUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? user = await appUserReadRepository.GetAppUserByIdWithRolesAsync(request.UserId, cancellationToken);

        if (user is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        AppRole? role = await appRoleReadRepository.GetByIdAsync(request.RoleId, cancellationToken);

        if (role is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        // null-check
        user.AppRoles ??= [];

        if (!user.AppRoles.Contains(role))
        {
            user.AppRoles.Add(role);
            await unitOfWork.SaveAsync(cancellationToken);
        }

        logger.LogInformation("Successfully assigned role {RoleName} (ID: {RoleId}) from user {UserId}.",
            role.Name, role.Id, user.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
