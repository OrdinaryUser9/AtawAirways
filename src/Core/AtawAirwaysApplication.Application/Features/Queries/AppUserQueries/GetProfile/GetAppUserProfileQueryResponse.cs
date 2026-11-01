namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetProfile;

public sealed record GetAppUserProfileQueryResponse
    (Guid Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    Guid? PassengerId,
    List<string> Roles);