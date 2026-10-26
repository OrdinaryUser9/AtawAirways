using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete.ErrorResults;

public class ErrorResult : Result
{
    public ErrorResult(HttpStatusCode statusCode) : base(false, statusCode)
    {
    }

    public ErrorResult(HttpStatusCode statusCode, string? message) : base(false, statusCode, message)
    {
    }
}
