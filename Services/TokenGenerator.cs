using ApiAutenticacaoDotNet8.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApiAutenticacaoDotNet8.Services
{
    public class TokenGenerator
    {
        public dynamic Generator(User user)
        {
            var claims = new List<Claim>
            {
                new Claim("Email", user.Email),
                new Claim("username", user.Username),
                new Claim("Id", user.Id.ToString())
            };
            var expires = DateTime.Now.AddHours(1);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ced0b6fd-e5f9-4b69-9b1b-9fffe9f6c22b"));
            var tokenData = new JwtSecurityToken(
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256), 
                claims: claims, expires:expires
                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenData);
            return new
            {
                acess_token = token,
                expiration = expires
            };
        }
    }
}
