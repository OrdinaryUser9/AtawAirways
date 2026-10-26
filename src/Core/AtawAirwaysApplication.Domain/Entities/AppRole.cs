using AtawAirwaysApplication.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class AppRole : BaseEntity
{
    public string Name { get; set; }
    public List<AppUser> AppUsers { get; set; } = [];
}
