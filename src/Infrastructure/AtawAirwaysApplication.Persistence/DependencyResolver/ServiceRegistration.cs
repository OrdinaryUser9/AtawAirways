using AtawAirwaysApplication.Application.Abstractions.Repositories;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AircraftRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AirportRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.BookingRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.FlightRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.PassengerRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.PositionRepository;
using AtawAirwaysApplication.Application.Abstractions.Repositories.WorkerRepository;
using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Persistence.Contexts;
using AtawAirwaysApplication.Persistence.Repositories;
using AtawAirwaysApplication.Persistence.Repositories.AircraftRepository;
using AtawAirwaysApplication.Persistence.Repositories.AirportRepository;
using AtawAirwaysApplication.Persistence.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Persistence.Repositories.AppUserRepository;
using AtawAirwaysApplication.Persistence.Repositories.BookingRepository;
using AtawAirwaysApplication.Persistence.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Persistence.Repositories.FlightRepository;
using AtawAirwaysApplication.Persistence.Repositories.PassengerRepository;
using AtawAirwaysApplication.Persistence.Repositories.PositionRepository;
using AtawAirwaysApplication.Persistence.Repositories.WorkerRepository;
using AtawAirwaysApplication.Persistence.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.DependencyResolver;

public static class ServiceRegistration
{
    public static IServiceCollection AddPersistenceService(this IServiceCollection services)
    {
        services.AddScoped<AppDbContext>();

        services.AddScoped<ITokenProvider, TokenProvider>();

        services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
        services.AddScoped(typeof(IWriteRepository<>), typeof(WriteRepository<>));

        services.AddScoped<IAircraftReadRepository, AircraftReadRepository>();
        services.AddScoped<IAircraftWriteRepository, AircraftWriteRepository>();

        services.AddScoped<IAirportReadRepository, AirportReadRepository>();
        services.AddScoped<IAirportWriteRepository, AirportWriteRepository>();

        services.AddScoped<IAppRoleReadRepository, AppRoleReadRepository>();
        services.AddScoped<IAppRoleWriteRepository, AppRoleWriteRepository>();

        services.AddScoped<IAppUserReadRepository, AppUserReadRepository>();
        services.AddScoped<IAppUserWriteRepository, AppUserWriteRepository>();
        
        services.AddScoped<IBookingReadRepository, BookingReadRepository>();
        services.AddScoped<IBookingWriteRepository, BookingWriteRepository>();

        services.AddScoped<ICrewMemberReadRepository, CrewMemberReadRepository>();
        services.AddScoped<ICrewMemberWriteRepository, CrewMemberWriteRepository>();

        services.AddScoped<IFlightReadRepository, FlightReadRepository>();
        services.AddScoped<IFlightWriteRepository, FlightWriteRepository>();

        services.AddScoped<IPassengerReadRepository, PassengerReadRepository>();
        services.AddScoped<IPassengerWriteRepository, PassengerWriteRepository>();

        services.AddScoped<IPositionReadRepository, PositionReadRepository>();
        services.AddScoped<IPositionWriteRepository, PositionWriteRepository>();

        services.AddScoped<IWorkerReadRepository, WorkerReadRepository>();
        services.AddScoped<IWorkerWriteRepository, WorkerWriteRepository>();

        return services;
    }
}
