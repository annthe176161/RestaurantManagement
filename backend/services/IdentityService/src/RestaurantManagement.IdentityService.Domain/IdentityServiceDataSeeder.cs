using Microsoft.AspNetCore.Identity;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.Uow;

namespace RestaurantManagement.IdentityService;

/// <summary>
/// Seeds default roles and Vietnamese test accounts for all 5 system roles.
/// </summary>
public class IdentityServiceDataSeeder : IDataSeedContributor, ITransientDependency
{
    public const string DefaultPassword = "123456";

    private static readonly (string RoleName, string UserName, string Email, string DisplayName)[] SeedAccounts =
    [
        ("SuperAdmin", "sep", "sep@nhahang.vn", "Sếp (Chủ chuỗi)"),
        ("BranchManager", "quanly", "quanly@nhahang.vn", "Quản lý cơ sở"),
        ("Staff", "nhanvien", "nhanvien@nhahang.vn", "Nhân viên phục vụ"),
        ("Kitchen", "bep", "bep@nhahang.vn", "Đầu bếp"),
        ("Customer", "khachhang", "khachhang@nhahang.vn", "Khách hàng")
    ];

    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IUserStore<IdentityUser> _userStore;
    private readonly IGuidGenerator _guidGenerator;

    public IdentityServiceDataSeeder(
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IUserStore<IdentityUser> userStore,
        IGuidGenerator guidGenerator)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _userStore = userStore;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        foreach (var (roleName, userName, email, displayName) in SeedAccounts)
        {
            await EnsureRoleExistsAsync(roleName);
            await EnsureUserExistsAsync(userName, email, displayName, roleName);
        }
    }

    private async Task EnsureRoleExistsAsync(string roleName)
    {
        var existing = await _roleManager.FindByNameAsync(roleName);
        if (existing != null)
        {
            return;
        }

        var role = new IdentityRole(_guidGenerator.Create(), roleName)
        {
            IsStatic = true,
            IsPublic = true
        };

        (await _roleManager.CreateAsync(role)).CheckErrors();
    }

    private async Task EnsureUserExistsAsync(string userName, string email, string displayName, string roleName)
    {
        var user = await _userManager.FindByNameAsync(userName);
        if (user == null)
        {
            user = new IdentityUser(_guidGenerator.Create(), userName, email)
            {
                Name = displayName
            };
            user.SetEmailConfirmed(true);

            var passwordHash = _userManager.PasswordHasher.HashPassword(user, DefaultPassword);
            if (_userStore is IUserPasswordStore<IdentityUser> passwordStore)
            {
                await passwordStore.SetPasswordHashAsync(user, passwordHash, CancellationToken.None);
            }

            (await _userManager.CreateAsync(user)).CheckErrors();
        }

        if (!await _userManager.IsInRoleAsync(user, roleName))
        {
            (await _userManager.AddToRoleAsync(user, roleName)).CheckErrors();
        }
    }
}
