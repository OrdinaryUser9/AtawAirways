using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.FlightRepository;

public class FlightReadRepository(AppDbContext context) :
    ReadRepository<Flight>(context),
    IFlightReadRepository
{
}
