using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AircraftRepository;

public class AircraftWriteRepository(AppDbContext context) :
    WriteRepository<Aircraft>(context),
    IAircraftWriteRepository
{
}
