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
    bool IsEmailUnique(string email, Guid? excludeAppUserId = null);
    Task<bool> IsEmailUniqueAsync(string email, Guid? excludeAppUserId = null, CancellationToken cancellationToken = default);
    bool IsUsernameUnique(string username, Guid? excludeAppUserId = null);
    Task<bool> IsUsernameUniqueAsync(string username, Guid? excludeAppUserId = null, CancellationToken cancellationToken = default);
}
