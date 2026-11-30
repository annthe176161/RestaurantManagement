using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Identity;

namespace RestaurantManagement.IdentityService.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : AbpControllerBase
{
    private const string DevSigningKey = "RestaurantManagement_Dev_SuperSecretKey_2026_32BytesMin!";

    private readonly IdentityUserManager _userManager;

    public AuthController(IdentityUserManager userManager)
    {
        _userManager = userManager;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> LoginAsync([FromBody] LoginRequestDto input)
    {
        if (string.IsNullOrWhiteSpace(input.UserNameOrEmail) || string.IsNullOrWhiteSpace(input.Password))
        {
            return BadRequest(new { message = "Vui lòng nhập tên đăng nhập và mật khẩu." });
        }

        var user = await _userManager.FindByNameAsync(input.UserNameOrEmail)
                   ?? await _userManager.FindByEmailAsync(input.UserNameOrEmail);

        if (user == null || !await _userManager.CheckPasswordAsync(user, input.Password))
        {
            return Unauthorized(new { message = "Sai tên đăng nhập hoặc mật khẩu." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles);

        return Ok(new LoginResponseDto
        {
            AccessToken = token,
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Name = user.Name,
            Roles = roles.ToArray()
        });
    }

    private static string GenerateJwtToken(IdentityUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("name", user.Name ?? user.UserName)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
            claims.Add(new Claim("role", role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DevSigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "RestaurantManagement.IdentityService",
            audience: "RestaurantManagement",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequestDto
{
    public string UserNameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Name { get; set; }
    public string[] Roles { get; set; } = [];
}
