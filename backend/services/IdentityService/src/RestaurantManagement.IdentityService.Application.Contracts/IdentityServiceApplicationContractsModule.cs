using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace RestaurantManagement.IdentityService;

[DependsOn(
    typeof(AbpDddApplicationContractsModule),
    typeof(IdentityServiceDomainSharedModule)
)]
public class IdentityServiceApplicationContractsModule : AbpModule
{
}
