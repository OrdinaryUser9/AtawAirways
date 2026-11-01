using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Features.Queries.AppUserQueries.GetById;

public sealed record GetAppUserByIdQueryResponse
    (Guid Id,
    string Username,
    string Email,
    string? FirstName,
    string? LastName,
    bool IsActive,
    bool IsDeleted,
    Guid? PassengerId,
    List<string> Roles,
    DateTime CreatedDate,
    DateTime? UpdatedDate);
