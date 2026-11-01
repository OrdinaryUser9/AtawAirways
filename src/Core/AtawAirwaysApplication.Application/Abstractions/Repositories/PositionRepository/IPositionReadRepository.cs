using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;

public interface IPositionReadRepository : IReadRepository<Position>
{
    bool IsNameUnique(string name, Guid? excludePositionId = null);
    Task<bool> IsNameUniqueAsync(string name, Guid? excludePositionId = null, CancellationToken cancellationToken = default);
}
