using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using ArtsyHubAPI.Data;
using ArtsyHubAPI.Models;
using ArtsyHubAPI.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using ArtsyHubAPI.Requests;
using ArtsyHubAPI.Utils;
using NuGet.Protocol;
using ArtsyHubAPI.Responses.Authentication;

namespace ArtsyHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("origin")]
    public class UsersController : ControllerBase
    {
        private readonly ProjectDataContext _context;
        private readonly IConfiguration _configuration;

        private readonly IConfiguration _configurationJWT;

        public UsersController(ProjectDataContext context, IConfiguration configuration)
        {
            this._context = context;
            this._configuration = configuration;
            this._configurationJWT = _configuration.GetSection("Jwt");
        }

        [AllowAnonymous]
        [HttpPost]
        [Consumes("application/json")]
        [Route("Login")]
        
        
        public IActionResult Login([FromBody] LoginSchema loginPage)
        {
            var user = (from u in _context.Users 
                        where u.Email == loginPage.Email 
                        select u).FirstOrDefault();

            if (user == null)
            {
                return new JsonResult("User not registered")
                {
                    ContentType = "application/json",
                    StatusCode = 401
                };
            }
            else if (!Secrecy.VerifyPassword(loginPage.Password, user.Password))
            {
                return new JsonResult("Password not verified")
                {
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }
            else
            {
                ResponseData.Data = new UserData 
                {
                    Id = user.Id,
                    Name = user.Name,
                    Surname = user.Surname,
                    Role = user.Role,
                    Token = GenerateJsonWebTokens(user)
                }; 
                return new JsonResult(ResponseData.Data)
                {
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
        }
        [AllowAnonymous]
        [HttpPost]
        [Consumes("application/json")]
        [Route("Register")]
        public IActionResult RegisterUser([FromBody] RegisterSchema registerSchema)
        {
            var registeredUser = (from u in _context.Users
                                  where u.Email == registerSchema.Email
                                  select u).FirstOrDefault();

            if (registeredUser != null)
            {
                return new JsonResult("User already Exists") 
                { 
                    ContentType = "application/json", 
                    StatusCode = 401
                };
            }
            else if (!registerSchema.Password.Equals(registerSchema.ConfirmPassword))
            {
                return new JsonResult("Passwords do not match")
                {
                    ContentType = "application/json",
                    StatusCode = 401
                };
            }
            else
            {
                var newUser = new Users
                {
                    Email = registerSchema.Email,
                    Name = registerSchema.Name,
                    Password = Secrecy.HashPassword(registerSchema.Password),
                    Surname = registerSchema.Surname,
                    Role = registerSchema.Role
                };
                _context.Add(newUser);

                try
                {
                    _context.SaveChanges();
                    ResponseData.Data = "Redirect to Login";
                    return new JsonResult(ResponseData.Data)
                    {
                        ContentType = "application/json",
                        StatusCode = 201
                    };
                }
                catch (Exception ex)
                {
                    ex.GetBaseException();
                    return new JsonResult("User not saved")
                    {
                        ContentType = "application/json",
                        StatusCode = 402
                    };
                }
            }
        }

        protected bool FindUser(int id)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return user.Equals(id.ToString());
        }

        

        private string GenerateJsonWebTokens(Users user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt").GetSection("Secret").Value!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.Aes128CbcHmacSha256);

            var claims = new[]
            {
                //new Claim(JwtRegisteredClaimNames.Iss, _configuration.GetSection("Jwt").GetSection("Issuer").Value!),
                //new Claim(JwtRegisteredClaimNames.Aud, _configuration.GetSection("Jwt").GetSection("Audience").Value!),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Surname, user.Surname),
                new Claim(ClaimTypes.Role, user.Role),
            };
            string audience = _configuration.GetSection("Jwt").GetSection("Audience").Value!;
            

                var token = new JwtSecurityToken(_configuration.GetSection("Jwt").GetSection("Issuer").Value,
                    audience,
                    claims,
                    null,
                    DateTime.Now.AddHours(2),
                    credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
