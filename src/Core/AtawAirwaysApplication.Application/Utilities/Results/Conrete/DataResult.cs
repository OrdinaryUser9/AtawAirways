using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete;

public class DataResult<T> : Result, IDataResult<T>
{
    public T? Data { get; }

    public DataResult(bool success, HttpStatusCode statusCode, T? data) : base(success, statusCode)
    {
        Data = data;
    }

    public DataResult(bool success, HttpStatusCode statusCode, T? data, string? message) : base(success, statusCode, message)
    {
        Data = data;
    }
}
