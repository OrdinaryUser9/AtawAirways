using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Services;

public interface IUploadService
{
    Task<IDataResult<string>> UploadAsync(IFormFile formFile, string webRootPath);
}
