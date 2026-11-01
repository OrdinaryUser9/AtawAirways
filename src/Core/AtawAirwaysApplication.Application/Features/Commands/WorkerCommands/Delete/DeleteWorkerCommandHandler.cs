using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
using AtawAirwaysApplication.Application.Abstractions.UnitOfWorks;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using AtawAirwaysApplication.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Commands.WorkerCommands.Delete;

internal class DeleteWorkerCommandHandler(
    IWorkerReadRepository workerReadRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeleteWorkerCommandHandler> logger) : IRequestHandler<DeleteWorkerCommandRequest, IResult>
{
    public async Task<IResult> Handle(DeleteWorkerCommandRequest request, CancellationToken cancellationToken)
    {
        Worker? worker = await workerReadRepository.GetByIdAsync(request.Id, cancellationToken);
        if (worker is null)
        {
            logger.LogWarning("Worker deletion failed: Worker with ID {WorkerId} was not found.", request.Id);
            return new ErrorResult(HttpStatusCode.NotFound);
        }

        worker.IsDeleted = true;

        await unitOfWork.SaveAsync(cancellationToken);

        logger.LogInformation("Successfully soft-deleted worker {WorkerId}.", worker.Id);

        return new SuccessResult(HttpStatusCode.OK);
    }
}
