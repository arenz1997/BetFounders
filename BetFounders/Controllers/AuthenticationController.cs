using BetFounders.Models;
using BetFounders.Services;
using Jose;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BetFounders.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly BetFounders.Services.IAuthenticationService _service;
    private readonly JwtOptions _jwtOptions;

    public AuthenticationController(
        BetFounders.Services.IAuthenticationService service,
        IOptions<JwtOptions> jwtOptions)
    {
        _service = service;
        _jwtOptions = jwtOptions.Value;
    }

    [AllowAnonymous]
    [HttpPost("Register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = await _service.Register(request);
        if (user == null)
            return BadRequest("Username already exists");

        return Ok(user);
    }

    [HttpPost("log-in")]
    public async Task<IActionResult> LogIn(LoginRequest request)
    {
        var user = await _service.Login(request);
        if (user == null)
            return Unauthorized();

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, request.Username)
    };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("gasdklgnkdsaghkasghkaghkasdgkagkandkagkfdkgdfnksn"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "BetFounders",
            audience: "BetFounders",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(7),
            signingCredentials: creds
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token)
        });
    }
}
