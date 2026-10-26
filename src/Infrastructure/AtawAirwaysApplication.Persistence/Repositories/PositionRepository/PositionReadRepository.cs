using AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.PositionRepository;

public class PositionReadRepository(AppDbContext context) :
    ReadRepository<Position>(context),
    IPositionReadRepository
{
}
