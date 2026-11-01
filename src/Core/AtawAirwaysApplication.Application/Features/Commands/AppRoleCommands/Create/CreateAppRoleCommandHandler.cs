using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppRoleCommands.Create;

internal class CreateAppRoleCommandHandler(
    IAppRoleWriteRepository appRoleWriteRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateAppRoleCommandRequest, IResult>
{
    public async Task<IResult> Handle(CreateAppRoleCommandRequest request, CancellationToken cancellationToken)
    {
        AppRole appRole = new()
        {
            Name = request.Name.Trim()
        };

        await appRoleWriteRepository.AddAsync(appRole, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return new SuccessResult(HttpStatusCode.Created);
    }
}
