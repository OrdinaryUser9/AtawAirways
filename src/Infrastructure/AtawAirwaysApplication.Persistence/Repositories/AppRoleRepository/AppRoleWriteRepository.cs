using AtawAirwaysApplication.Application.Abstractions.Repositories.AppRoleRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.AppRoleRepository;

public class AppRoleWriteRepository(AppDbContext context) :
    WriteRepository<AppRole>(context),
    IAppRoleWriteRepository
{
}
