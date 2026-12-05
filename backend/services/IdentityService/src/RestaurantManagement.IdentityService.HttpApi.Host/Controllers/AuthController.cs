using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RestaurantManagement.IdentityService.Auth;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using IdentityUser = Volo.Abp.Identity.IdentityUser;

namespace RestaurantManagement.IdentityService.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : AbpControllerBase
{
    private const string DevSigningKey = "RestaurantManagement_Dev_SuperSecretKey_2026_32BytesMin!";
    private const string Issuer = "RestaurantManagement.IdentityService";
    private const string Audience = "RestaurantManagement";

    private readonly IdentityUserManager _userManager;
    private readonly IUserStore<IdentityUser> _userStore;
    private readonly IRepository<IdentityUser, Guid> _userRepository;

    public AuthController(
        IdentityUserManager userManager,
        IUserStore<IdentityUser> userStore,
        IRepository<IdentityUser, Guid> userRepository)
    {
        _userManager = userManager;
        _userStore = userStore;
        _userRepository = userRepository;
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
        var branchId = GetUserBranchId(user);
        var token = GenerateJwtToken(user, roles, branchId);

        return Ok(new LoginResponseDto
        {
            AccessToken = token,
            UserId = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber,
            BranchId = branchId,
            Roles = roles.ToArray()
        });
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetProfileAsync()
    {
        var user = await GetAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(MapToProfileDto(user, roles));
    }

    [HttpPut("profile")]
    public async Task<ActionResult<UserProfileDto>> UpdateProfileAsync([FromBody] UpdateProfileDto input)
    {
        var user = await GetAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });
        }

        if (!string.IsNullOrWhiteSpace(input.Name))
        {
            user.Name = input.Name.Trim();
        }

        if (!string.IsNullOrWhiteSpace(input.Email) &&
            !string.Equals(user.Email, input.Email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await _userManager.SetEmailAsync(user, input.Email.Trim());
            if (!emailResult.Succeeded)
            {
                return BadRequest(new { message = string.Join("; ", emailResult.Errors.Select(e => e.Description)) });
            }
        }

        var phone = input.PhoneNumber?.Trim();
        if (!string.Equals(user.PhoneNumber, phone, StringComparison.Ordinal))
        {
            var phoneResult = await _userManager.SetPhoneNumberAsync(user, phone);
            if (!phoneResult.Succeeded)
            {
                return BadRequest(new { message = string.Join("; ", phoneResult.Errors.Select(e => e.Description)) });
            }
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", updateResult.Errors.Select(e => e.Description)) });
        }

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(MapToProfileDto(user, roles));
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto input)
    {
        var user = await GetAuthenticatedUserAsync();
        if (user == null)
        {
            return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ hoặc đã hết hạn." });
        }

        if (string.IsNullOrWhiteSpace(input.CurrentPassword) || string.IsNullOrWhiteSpace(input.NewPassword))
        {
            return BadRequest(new { message = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới." });
        }

        if (input.NewPassword.Length < 6)
        {
            return BadRequest(new { message = "Mật khẩu mới phải có ít nhất 6 ký tự." });
        }

        if (!await _userManager.CheckPasswordAsync(user, input.CurrentPassword))
        {
            return BadRequest(new { message = "Mật khẩu hiện tại không chính xác." });
        }

        var passwordHash = _userManager.PasswordHasher.HashPassword(user, input.NewPassword);
        if (_userStore is IUserPasswordStore<IdentityUser> passwordStore)
        {
            await passwordStore.SetPasswordHashAsync(user, passwordHash, CancellationToken.None);
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return BadRequest(new { message = string.Join("; ", result.Errors.Select(e => e.Description)) });
        }

        return Ok(new { message = "Đổi mật khẩu thành công!" });
    }

    private async Task<IdentityUser?> GetAuthenticatedUserAsync()
    {
        var authHeader = Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var token = authHeader["Bearer ".Length..].Trim();
        var handler = new JwtSecurityTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DevSigningKey));

        try
        {
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(2)
            }, out _);

            var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                      ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(sub, out var userId)
                ? await _userManager.FindByIdAsync(userId.ToString())
                : null;
        }
        catch
        {
            return null;
        }
    }

    private static Guid? GetUserBranchId(IdentityUser user)
    {
        var raw = user.GetProperty<string>("BranchId");
        return Guid.TryParse(raw, out var id) ? id : null;
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserProfileDto>>> GetUsersAsync()
    {
        var users = await _userRepository.GetListAsync();
        var result = new List<UserProfileDto>();
        foreach (var u in users.OrderBy(x => x.UserName))
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(MapToProfileDto(u, roles));
        }
        return Ok(result);
    }

    [HttpPut("users/{id:guid}/branch")]
    public async Task<ActionResult<UserProfileDto>> AssignUserBranchAsync(Guid id, [FromBody] AssignUserBranchDto input)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            return NotFound(new { message = "Không tìm thấy tài khoản." });
        }

        user.SetProperty("BranchId", input.BranchId?.ToString() ?? string.Empty);
        await _userManager.UpdateAsync(user);
        var roles = await _userManager.GetRolesAsync(user);
        return Ok(MapToProfileDto(user, roles));
    }

    private static UserProfileDto MapToProfileDto(IdentityUser user, IList<string> roles) => new()
    {
        UserId = user.Id,
        UserName = user.UserName,
        Email = user.Email,
        Name = user.Name,
        PhoneNumber = user.PhoneNumber,
        BranchId = GetUserBranchId(user),
        Roles = roles.ToArray()
    };

    private static string GenerateJwtToken(IdentityUser user, IList<string> roles, Guid? branchId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("name", user.Name ?? user.UserName),
            new("branchId", branchId?.ToString() ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
            claims.Add(new Claim("role", role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DevSigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
