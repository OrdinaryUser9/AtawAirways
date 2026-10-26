using AtawAirwaysApplication.Application.Abstractions.Services;
using AtawAirwaysApplication.Application.DTOs;
using AtawAirwaysApplication.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AtawAirwaysApplication.Persistence.Services;

public class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    public TokenDto CreateToken(AppUser user, List<string> roles, int minutes)
    {
        TokenDto token = new TokenDto();

        List<Claim> claims = new()
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        //foreach (var role in roles)
            //claims.Add(new Claim(ClaimTypes.Role, role));

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        // come back

        SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(configuration["Jwt:SecurityKey"]));

        token.AccessTokenExpiration = DateTime.UtcNow.AddMinutes(minutes);

        JwtSecurityToken securityToken = new(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: token.AccessTokenExpiration,
            signingCredentials: new(securityKey, SecurityAlgorithms.HmacSha256));

        JwtSecurityTokenHandler tokenHandler = new();

        token.AccessToken = tokenHandler.WriteToken(securityToken);
        token.RefreshToken = CreateRefreshToken();

        return token;
    }

    private static string CreateRefreshToken()
    {
        byte[] number = new byte[32];
        using RandomNumberGenerator random = RandomNumberGenerator.Create();
        random.GetBytes(number);
        return Convert.ToBase64String(number);
    }
}
