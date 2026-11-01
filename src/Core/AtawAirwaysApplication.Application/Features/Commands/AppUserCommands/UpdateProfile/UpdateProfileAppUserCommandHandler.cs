using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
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

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.UpdateProfile;

internal class UpdateProfileAppUserCommandHandler(IAppUserReadRepository appUserReadRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProfileAppUserCommandRequest, IDataResult<UpdateProfileAppUserCommandResponse>>
{
    public async Task<IDataResult<UpdateProfileAppUserCommandResponse>> Handle(UpdateProfileAppUserCommandRequest request, CancellationToken cancellationToken)
    {
        AppUser? findUser = await appUserReadRepository.GetByIdAsync(request.UserId, cancellationToken);

        if (findUser is null)
            return new ErrorDataResult<UpdateProfileAppUserCommandResponse>(HttpStatusCode.NotFound);

        {
            findUser.FirstName = request.FirstName.Trim();
            findUser.LastName = request.LastName.Trim();
            findUser.PassengerId = request.PassengerId;
        }

        await unitOfWork.SaveAsync(cancellationToken);

        UpdateProfileAppUserCommandResponse response = new(
            UserId: findUser.Id,
            Username: findUser.Username,
            Email: findUser.Email,
            FirstName: findUser.FirstName,
            LastName: findUser.LastName,
            PassengerId: findUser.PassengerId);

        return new SuccessDataResult<UpdateProfileAppUserCommandResponse>(response, HttpStatusCode.OK);
    }
}
