namespace AtawAirwaysApplication.Application.Features.Queries.AircraftQueries.GetAll;

public sealed record GetAllAircraftsQueryResponse
    (Guid Id,
    string RegistrationNumber,
    string Model,
    string Manufacturer,
    int ManufactureYear,
    string IssuerCountry,
    int PassengerCapacity,
    int? TankCapacity);