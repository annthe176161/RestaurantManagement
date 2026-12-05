using Volo.Abp.Application;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace RestaurantManagement.EmployeeService;

[DependsOn(
    typeof(AbpDddApplicationModule),
    typeof(AbpAutoMapperModule),
    typeof(EmployeeServiceDomainModule),
    typeof(EmployeeServiceApplicationContractsModule)
)]
public class EmployeeServiceApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<EmployeeServiceApplicationModule>();
        });
    }
}
