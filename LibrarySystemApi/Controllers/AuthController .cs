using AutoMapper;
using LibrarySystemApi.DAL.DTOs;
using LibrarySystemApi.DAL.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibrarySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly IConfiguration config;
        private readonly IMapper mapper;

        public AuthController(UserManager<AppUser> userManager, IConfiguration config, IMapper mapper)
        {
            this.userManager = userManager;
            this.config = config;
            this.mapper = mapper;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var userExists = await userManager.FindByNameAsync(dto.Username);
            if (userExists != null)
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = "Error", Message = "User already exists!" });

            var user = mapper.Map<AppUser>(dto);
            //AppUser user = new AppUser()
            //{
            //    Email = dto.Email,
            //    SecurityStamp = Guid.NewGuid().ToString(),
            //    UserName = dto.Username
            //};

            var result = await userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            return Ok("User created successfully!");

        }

        [HttpPost("LogIn")]
        public async Task<IActionResult> LogIn(LoginDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Invalid email or password");

            var token = GenerateToken(user);

            return Ok(new { token });
        }
        private string GenerateToken(AppUser user)
        {
            var claims = new[]
        {
            new Claim("userid", user.Id),
            new Claim(ClaimTypes.Email, user.Email),
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

            // ============================================    الاكثر تقدما في المشاريع الكبيره 
            //var jwtKey = config["Jwt:Key"];
            //var jwtIssuer = config["Jwt:Issuer"];
            //var jwtAudience = config["Jwt:Audience"];
            //var expireMinutes = int.TryParse(config["Jwt:ExpireMinutes"], out var m) ? m : 60;

            //var claims = new[]
            //{
            //    new Claim(JwtRegisteredClaimNames.Sub, user.UserName ?? string.Empty),
            //    new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            //    new Claim(ClaimTypes.NameIdentifier, user.Id),
            //    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            //};

            //var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            //var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //var token = new JwtSecurityToken(
            //    issuer: jwtIssuer,
            //    audience: jwtAudience,
            //    claims: claims,
            //    expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            //    signingCredentials: creds
            //);

            //return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
