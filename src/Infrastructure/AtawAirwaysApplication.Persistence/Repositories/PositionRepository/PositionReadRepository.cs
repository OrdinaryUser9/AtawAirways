using AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.PositionRepository;

public class PositionReadRepository(AppDbContext context) :
    ReadRepository<Position>(context),
    IPositionReadRepository
{
    public bool IsNameUnique(string name, Guid? excludePositionId = null)
    {
        return !Table
            .Any(p => p.Name == name &&
                           (!excludePositionId.HasValue || p.Id != excludePositionId.Value));
    }

    public async Task<bool> IsNameUniqueAsync(string name, Guid? excludePositionId = null, CancellationToken cancellationToken = default)
    {
        return !await Table
            .AnyAsync(p => p.Name == name &&
                           (!excludePositionId.HasValue || p.Id != excludePositionId.Value),
                           cancellationToken);
    }
}
