using AtawAirwaysApplication.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.
            HasQueryFilter(u => !u.IsDeleted); // may be redundant
        
        builder
            .HasMany(u => u.AppRoles)
            .WithMany(r => r.AppUsers)
            .UsingEntity(j => j.ToTable("AppUserRoles"));
    }
}
