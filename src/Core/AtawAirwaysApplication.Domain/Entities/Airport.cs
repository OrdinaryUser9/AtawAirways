using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Entities;

public class Airport : IEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;
    public string Name { get; set; }
    public string City { get; set; }
    public string CountryCode { get; set; }
}
