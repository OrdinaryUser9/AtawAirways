namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetList;

public sealed record GetAppUserListQueryResponse
    (Guid Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    Guid? PassengerId,
    List<string> Roles);