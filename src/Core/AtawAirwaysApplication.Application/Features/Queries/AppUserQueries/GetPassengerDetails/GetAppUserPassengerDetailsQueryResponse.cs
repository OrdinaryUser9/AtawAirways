using AtawAirwaysApplication.Application.DTOs;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetPassengerDetails;

public sealed record GetAppUserPassengerDetailsQueryResponse
    (Guid Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    PassengerDetailsDto? Passenger);