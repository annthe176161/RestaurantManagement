using AutoMapper;
using RestaurantManagement.BranchService.Branches;
using RestaurantManagement.BranchService.Entities;

namespace RestaurantManagement.BranchService;

/// <summary>
/// Cấu hình AutoMapper cho BranchService.
/// </summary>
public class BranchAutoMapperProfile : Profile
{
    public BranchAutoMapperProfile()
    {
        CreateMap<Branch, BranchDto>();
    }
}
