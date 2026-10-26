using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Abstract;

public interface IResult
{
    bool Success { get; }
    HttpStatusCode StatusCode { get; }
    string? Message { get; }
}
