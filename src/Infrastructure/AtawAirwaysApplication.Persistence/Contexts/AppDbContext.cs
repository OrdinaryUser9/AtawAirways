using AtawAirwaysApplication.Domain.Common;
using AtawAirwaysApplication.Domain.Common.Interfaces;
using AtawAirwaysApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        foreach(var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(IEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            if (entityType.BaseType != null)
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "e");

            var property = Expression.Property(
                parameter,
                nameof(IEntity.IsDeleted));

            var filter = Expression.Lambda(
                Expression.Not(property),
                parameter);

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(filter);
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach(var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedDate = DateTime.UtcNow;

                bool isNowDeleted = entry.Entity.IsDeleted;
                bool wasPreviouslyDeleted = entry.OriginalValues.GetValue<bool>(nameof(BaseEntity.IsDeleted));

                if (isNowDeleted && !wasPreviouslyDeleted)
                {
                    entry.Entity.DeletedDate ??= DateTime.UtcNow;
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    public virtual DbSet<Aircraft> Aircrafts { get; set; }
    public virtual DbSet<Airport> Airports { get; set; }
    public virtual DbSet<AppRole> AppRoles { get; set; }
    public virtual DbSet<AppUser> AppUsers { get; set; }
    public virtual DbSet<Booking> Bookings { get; set; }
    public virtual DbSet<CrewMember> CrewMembers { get; set; }
    public virtual DbSet<Flight> Flights { get; set; }
    public virtual DbSet<Passenger> Passengers { get; set; }
    public virtual DbSet<Position> Positions { get; set; }
    public virtual DbSet<Worker> Workers { get; set; }
}
