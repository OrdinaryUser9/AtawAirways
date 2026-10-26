using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ForgotPassword;

public sealed record ForgotPasswordAppUserCommandRequest
    (string Email) : IRequest<IResult>;
