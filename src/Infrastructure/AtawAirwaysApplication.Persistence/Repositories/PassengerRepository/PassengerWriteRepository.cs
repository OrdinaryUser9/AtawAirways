using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.PassengerRepository;

public class PassengerWriteRepository(AppDbContext context) :
    WriteRepository<Passenger>(context),
    IPassengerWriteRepository
{
}
