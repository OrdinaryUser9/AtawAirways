using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AppRoleRepository;

public class AppRoleReadRepository(AppDbContext context)
    : ReadRepository<AppRole>(context), 
    IAppRoleReadRepository
{
    public AppRole? GetAppRoleByName(string roleName)
    {
        return Table.FirstOrDefault(x => x.Name == roleName);
    }

    public async Task<AppRole?> GetAppRoleByNameAsync(string roleName, CancellationToken cancellationToken = default)
    {
        return await Table.FirstOrDefaultAsync(x => x.Name == roleName, cancellationToken);
    }
}
