using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Position : IEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;
    public string Name { get; set; }
}
