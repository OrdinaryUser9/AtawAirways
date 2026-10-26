using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.WorkerRepository;

public class WorkerWriteRepository(AppDbContext context) :
    WriteRepository<Worker>(context),
    IWorkerWriteRepository
{
}
