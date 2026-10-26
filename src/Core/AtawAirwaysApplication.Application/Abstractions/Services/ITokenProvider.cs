using AtawAirwaysApplication.Application.DTOs;
using AtawAirwaysApplication.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AtawAirwaysApplication.Application.Abstractions.Services;

public interface ITokenProvider
{
    TokenDto CreateToken(AppUser user, List<string> roles, int minutes);
}
