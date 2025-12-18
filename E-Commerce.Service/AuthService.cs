using E_Commerce.Core.Entities.Identity;
using E_Commerce.Core.Service.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration configuration;

        public AuthService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public async Task<string> CreateTokenAsync(UserApp user, UserManager<UserApp> userManager)
        {
            //Private Claims
            var AuthClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.GivenName,user.UserName), //user name
                new Claim(ClaimTypes.Email,user.Email) //Email
            };

            // Roles
            var Roles = await userManager.GetRolesAsync(user);
            foreach (var role in Roles)
            {
                AuthClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            //secret key install Microsoft.AspNetCore.Authentication.JwtBearer" Version="6.0.36"
            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:secretkey"]));

            var token = new JwtSecurityToken(
                // register Claims
                audience: configuration["JWT:audience"],
                issuer: configuration["JWT:issuer"],
                expires: DateTime.UtcNow.AddDays(double.Parse(configuration["JWT:durationinday"])),
                // Private Claims
                claims:AuthClaims,
                signingCredentials:new SigningCredentials(AuthKey,SecurityAlgorithms.Aes192CbcHmacSha384)
                ) ;

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
