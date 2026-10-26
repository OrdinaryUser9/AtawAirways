using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.AppUserCommands.Register;

public sealed record RegisterAppUserCommandRequest
    (string Username,
    string Email,
    string? FirstName,
    string? LastName,
    string Password,
    string ConfirmPassword) : IRequest<IResult>;
