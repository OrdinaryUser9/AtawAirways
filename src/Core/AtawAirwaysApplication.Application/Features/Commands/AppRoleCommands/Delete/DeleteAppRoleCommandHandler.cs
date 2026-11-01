using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.Delete;

internal class DeleteAppRoleCommandHandler(
    IAppRoleReadRepository appRoleReadRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteAppRoleCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteAppRoleCommandRequest request, CancellationToken cancellationToken)
    {
        AppRole? role = await appRoleReadRepository.GetByIdAsync(request.Id, cancellationToken);

        if (role is null)
            return new ErrorResult(HttpStatusCode.NotFound);

        {
            role.IsDeleted = true;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
