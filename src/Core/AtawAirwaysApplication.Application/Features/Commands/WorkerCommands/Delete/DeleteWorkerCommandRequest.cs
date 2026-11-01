using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Delete;

public sealed record DeleteWorkerCommandRequest(
    Guid Id) : IRequest<IResult>;
