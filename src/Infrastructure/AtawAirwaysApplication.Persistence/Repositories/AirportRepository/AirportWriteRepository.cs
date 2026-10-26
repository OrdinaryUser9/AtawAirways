using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AirportRepository;

public class AirportWriteRepository(AppDbContext context) :
    WriteRepository<Airport>(context),
    IAirportWriteRepository
{
}
