using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Application.Utilities.Results.Conrete;

public class Result : IResult
{
    public bool Success { get; }

    public HttpStatusCode StatusCode { get; }

    public string? Message { get; }

    public Result(bool success, HttpStatusCode statusCode)
    {
        Success = success;
        StatusCode = statusCode;
    }

    public Result(bool success, HttpStatusCode statusCode, string? message) : this(success, statusCode)
    {
        Message = message;
    }
}
