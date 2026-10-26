using AtawAirwaysApplication.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;

public class SuccessDataResult<T> : DataResult<T>
{
    public SuccessDataResult(HttpStatusCode statusCode) : base(true, statusCode, default)
    {
    }

    public SuccessDataResult(T? data, HttpStatusCode statusCode) : base(true, statusCode, data)
    {
    }

    public SuccessDataResult(HttpStatusCode statusCode, string? message) : base(true, statusCode, default, message)
    {
    }

    public SuccessDataResult(T? data, HttpStatusCode statusCode, string? message) : base(true, statusCode, data, message)
    {
    }
}
