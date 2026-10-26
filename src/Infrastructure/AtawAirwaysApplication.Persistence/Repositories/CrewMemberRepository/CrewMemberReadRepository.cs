using AtawAirwaysApplication.Application.Abstractions.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.CrewMemberRepository;

public class CrewMemberReadRepository(AppDbContext context) :
    ReadRepository<CrewMember>(context),
    ICrewMemberReadRepository
{
}
