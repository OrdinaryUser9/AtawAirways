using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.ResetPassword;

public sealed record ResetPasswordAppUserCommandRequest
    (string Email,
    string ResetToken,
    string NewPassword,
    string ConfirmNewPassword) : IRequest<IResult>;
