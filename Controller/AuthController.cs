using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace PokemonMiniApi.Controller;
[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
    private  IConfiguration _config;

    public AuthController(IConfiguration _config)
    {
        this._config = _config;
    }

    [HttpPost("login ")]
    public IActionResult login(string username,string password)
    {
        if (username != "Admin" && password != "password")
            return Unauthorized();
        var Claims = new[]
        {
            new Claim(ClaimTypes.Name,username),new Claim(ClaimTypes.Role,"admin")
        };
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: Claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(_config["Jwt:ExpiresInMinutes"])),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );
            return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token)
                }
            );
    }
}