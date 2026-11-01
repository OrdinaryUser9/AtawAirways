namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.Get;

public sealed record GetAircraftByIdQueryResponse
    (Guid Id,
    string RegistrationNumber,
    string Model,
    string Manufacturer,
    int ManufactureYear,
    string IssuerCountry,
    int PassengerCapacity,
    int? TankCapacity);