using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Domain.Common.Interfaces;

public interface IEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
}
