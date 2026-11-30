using Volo.Abp.Application;
using Volo.Abp.Modularity;

namespace RestaurantManagement.EmployeeService;

[DependsOn(
    typeof(AbpDddApplicationContractsModule),
    typeof(EmployeeServiceDomainSharedModule)
)]
public class EmployeeServiceApplicationContractsModule : AbpModule
{
}
