using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Delete;

public class DeleteWorkerCommandValidator : AbstractValidator<DeleteWorkerCommandRequest>
{
    public DeleteWorkerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Worker ID is required.");
    }
}
