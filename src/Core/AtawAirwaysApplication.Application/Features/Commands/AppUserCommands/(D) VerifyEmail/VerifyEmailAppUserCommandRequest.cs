using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.VerifyEmail;

public sealed record VerifyEmailAppUserCommandRequest
    (Guid UserId,
    string Token) : IRequest<IResult>;
