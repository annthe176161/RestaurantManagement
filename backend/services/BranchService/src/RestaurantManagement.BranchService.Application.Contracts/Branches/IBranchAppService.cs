using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace RestaurantManagement.BranchService.Branches;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý cơ sở nhà hàng.
/// </summary>
public interface IBranchAppService : IApplicationService
{
    Task<PagedResultDto<BranchDto>> GetListAsync(PagedAndSortedResultRequestDto input);
    Task<BranchDto> GetAsync(Guid id);
    Task<BranchDto> CreateAsync(CreateUpdateBranchDto input);
    Task<BranchDto> UpdateAsync(Guid id, CreateUpdateBranchDto input);
    Task DeleteAsync(Guid id);
}
