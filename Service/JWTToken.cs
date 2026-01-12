using Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Entities;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Service
{
    public class JWTToken
    {
        private readonly JWTOptions _options;
        public JWTToken(IOptions<JWTOptions> options)
        {
            _options=options.Value;
        }
        public string generateToken(UserEntity user)
        {
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.Role,user.role),
                new Claim(ClaimTypes.NameIdentifier,user.id.ToString())
            };
            var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey)), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
               claims: claim,
               signingCredentials: credentials,
               expires: DateTime.UtcNow.AddHours(_options.ExpiresHours)
               );
            var finaltoken= new JwtSecurityTokenHandler().WriteToken(token);
            return finaltoken;
        }
    }
}
