using AtawAirwaysApplication.Application.Abstractions.Repositories.CrewMemberRepository;
using AtawAirwaysApplication.Domain.Entities;
using AtawAirwaysApplication.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Repositories.CrewMemberRepository;

public class CrewMemberWriteRepository(AppDbContext context) :
    WriteRepository<CrewMember>(context),
    ICrewMemberWriteRepository
{
}
