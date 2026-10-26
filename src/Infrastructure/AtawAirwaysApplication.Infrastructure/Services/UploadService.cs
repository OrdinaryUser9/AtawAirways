using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.Utilities.Results.Abstract;
using AtawAirwaysApplication.Application.Utilities.Results.Conrete.SuccessResults;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AtawAirwaysApplication.Infrastructure.Services;

public class UploadService : IUploadService
{
    public async Task<IDataResult<string>> UploadAsync(IFormFile formFile, string webRootPath)
    {
        var path = "/uploads/" + Guid.NewGuid().ToString() + formFile.FileName;

        using FileStream fileStream = new(webRootPath + path, FileMode.Create);

        await formFile.CopyToAsync(fileStream);

        return new SuccessDataResult<string>(path, HttpStatusCode.OK);
    }
}
