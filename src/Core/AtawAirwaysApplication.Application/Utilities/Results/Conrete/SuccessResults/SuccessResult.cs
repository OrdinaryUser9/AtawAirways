using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;

public class SuccessResult : Result
{
    public SuccessResult(HttpStatusCode statusCode) : base(true, statusCode)
    {
    }

    public SuccessResult(HttpStatusCode statusCode, string? message) : base(true, statusCode, message)
    {
    }
}
