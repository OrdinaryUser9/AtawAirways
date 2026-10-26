using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;

public class ErrorDataResult<T> : DataResult<T>
{
    public ErrorDataResult(HttpStatusCode statusCode) : base(false, statusCode, default)
    {
    }

    public ErrorDataResult(T? data, HttpStatusCode statusCode) : base(false, statusCode, data)
    {
    }

    public ErrorDataResult(HttpStatusCode statusCode, string? message) : base(false, statusCode, default, message)
    {
    }

    public ErrorDataResult(T? data, HttpStatusCode statusCode, string? message) : base(false, statusCode, data, message)
    {
    }
}
