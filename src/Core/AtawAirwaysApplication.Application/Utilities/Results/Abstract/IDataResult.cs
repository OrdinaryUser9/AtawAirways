using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Abstract;

public interface IDataResult<T> : IResult
{
    T? Data { get; }
}
