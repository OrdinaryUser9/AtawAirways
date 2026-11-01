using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;

public interface IAppUserReadRepository : IReadRepository<AppUser>
{
    AppUser? GetAppUserByIdWithPassengerDetails(Guid id);
    Task<AppUser?> GetAppUserByIdWithPassengerDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    AppUser? GetAppUserByIdWithRoles(Guid id);
    Task<AppUser?> GetAppUserByIdWithRolesAsync(Guid id, CancellationToken cancellationToken = default);
    AppUser? GetAppUserByUsernameWithRoles(string username);
    Task<AppUser?> GetAppUserByUsernameWithRolesAsync(string username, CancellationToken cancellationToken = default);
    AppUser? GetAppUserByEmailWithRoles(string email);
    Task<AppUser?> GetAppUserByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default);
    AppUser? GetAppUserByRefreshTokenWithRoles(string refreshToken);
    Task<AppUser?> GetAppUserByRefreshTokenWithRolesAsync(string refreshToken, CancellationToken cancellationToken = default);
    bool AppUserExistsByEmail(string email);
    Task<bool> AppUserExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    bool AppUserExistsByUsername(string username);
    Task<bool> AppUserExistsByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
