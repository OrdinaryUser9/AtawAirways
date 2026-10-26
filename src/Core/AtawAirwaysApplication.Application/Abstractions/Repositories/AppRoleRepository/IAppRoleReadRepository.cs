using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;

public interface IAppRoleReadRepository : IReadRepository<AppRole>
{
    AppRole? GetAppRoleByName(string roleName);
    Task<AppRole?> GetAppRoleByNameAsync(string roleName, CancellationToken cancellationToken = default);
}
