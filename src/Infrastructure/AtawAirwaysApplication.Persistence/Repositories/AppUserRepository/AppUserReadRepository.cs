using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AppUserRepository;

public class AppUserReadRepository(AppDbContext context) :
    ReadRepository<AppUser>(context),
    IAppUserReadRepository
{
    public AppUser? GetAppUserByIdWithPassengerDetails(Guid id)
    {
        return Table
            .Include(x => x.Passenger)
            .FirstOrDefault(x => x.Id == id);
    }

    public Task<AppUser?> GetAppUserByIdWithPassengerDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Table
            .Include(x => x.Passenger)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public AppUser? GetAppUserByIdWithRoles(Guid id)
    {
        return Table
            .Include(u => u.AppRoles)
            .FirstOrDefault(x => x.Id== id);
    }

    public async Task<AppUser?> GetAppUserByIdWithRolesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Table
            .Include(u => u.AppRoles)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public AppUser? GetAppUserByUsernameWithRoles(string username)
    {
        return Table
            .Include(u => u.AppRoles)
            .FirstOrDefault(x => x.Username == username);
    }

    public async Task<AppUser?> GetAppUserByUsernameWithRolesAsync(string username, CancellationToken cancellationToken = default)
    {
        return await Table
            .Include(u => u.AppRoles)
            .FirstOrDefaultAsync(x => x.Username == username, cancellationToken);
    }

    public AppUser? GetAppUserByEmailWithRoles(string email)
    {
        return Table
            .Include(u => u.AppRoles)
            .FirstOrDefault(x => x.Email == email);
    }

    public async Task<AppUser?> GetAppUserByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Table
            .Include(u => u.AppRoles)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public AppUser? GetAppUserByRefreshTokenWithRoles(string refreshToken)
    {
        return Table
            .Include(u => u.AppRoles)
            .FirstOrDefault(x => x.RefreshToken == refreshToken);
    }

    public async Task<AppUser?> GetAppUserByRefreshTokenWithRolesAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        return await Table
            .Include(u => u.AppRoles)
            .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken, cancellationToken);
    }

    public bool IsEmailUnique(string email, Guid? excludeAppUserId = null)
    {
        return !Table
            .Any(u => u.Email == email &&
                    (!excludeAppUserId.HasValue || u.Id != excludeAppUserId.Value));
    }

    public async Task<bool> IsEmailUniqueAsync(string email, Guid? excludeAppUserId = null, CancellationToken cancellationToken = default)
    {
        return !await Table
            .AnyAsync(u => u.Email == email &&
                           (!excludeAppUserId.HasValue || u.Id != excludeAppUserId.Value),
                           cancellationToken);
    }

    public bool IsUsernameUnique(string username, Guid? excludeAppUserId = null)
    {
        return !Table
            .Any(u => u.Username == username &&
                    (!excludeAppUserId.HasValue || u.Id != excludeAppUserId.Value));
    }

    public async Task<bool> IsUsernameUniqueAsync(string username, Guid? excludeAppUserId = null, CancellationToken cancellationToken = default)
    {
        return !await Table
            .AnyAsync(u => u.Username == username &&
                           (!excludeAppUserId.HasValue || u.Id != excludeAppUserId.Value),
                           cancellationToken);
    }
}
