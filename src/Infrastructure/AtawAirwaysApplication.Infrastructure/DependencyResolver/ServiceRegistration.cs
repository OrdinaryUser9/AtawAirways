using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Infrastructure.DependencyResolver;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IUploadService, UploadService>();

        return services;
    }
}
