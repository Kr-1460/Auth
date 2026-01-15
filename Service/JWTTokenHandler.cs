using Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Domain.Entities;

namespace Service;

public sealed class JWTTokenHandler:IJWTTokenHandler
{
    private readonly JWTOptions _options;

    public JWTTokenHandler(IOptions<JWTOptions> options)
    {
        _options=options.Value;
    }

    public string GenerateToken(User user)
    {
        var claim = new List<Claim>
        {
            new Claim(ClaimTypes.Role,user.Role.ToString()),
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString())
        };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
           claims: claim,
           signingCredentials: credentials,
           expires: DateTime.UtcNow.AddHours(_options.ExpiresHours)
           );
        var finaltoken= new JwtSecurityTokenHandler().WriteToken(token);
        return finaltoken;
    }
}
