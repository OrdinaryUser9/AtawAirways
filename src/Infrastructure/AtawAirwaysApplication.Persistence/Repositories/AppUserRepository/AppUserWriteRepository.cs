using AtawAirwaysApplication.Application.Abstractions.Repositories.AppUserRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AppUserRepository;

public class AppUserWriteRepository(AppDbContext context) :
    WriteRepository<AppUser>(context),
    IAppUserWriteRepository
{
}
