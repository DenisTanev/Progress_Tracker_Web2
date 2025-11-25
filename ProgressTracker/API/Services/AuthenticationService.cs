using Common.Entities;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Services
{
    public class AuthenticationService
    {
        public string CreateJwtToken(User user)
        {
            var claims = new Claim[]
            {
                new Claim("LoggedUserId", user.Id.ToString())
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes("!Password123!Password123!Password123")
            );
            SigningCredentials cred =
                new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                "fmi",
                "front-end",
                claims,
                null,
                DateTime.Now.AddMinutes(10),
                cred
            );

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

            return handler.WriteToken(token);
        }
    }
}
