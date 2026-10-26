using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.UpdateProfile;

public sealed record UpdateProfileAppUserCommandRequest(
    Guid UserId,
    string? FirstName,
    string? LastName,
    Guid? PassengerId) : IRequest<IDataResult<UpdateProfileAppUserCommandResponse>>;
