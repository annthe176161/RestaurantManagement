using RestaurantManagement.EmployeeService.Common;
using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.EmployeeService.Employees;

/// <summary>
/// Xử lý nghiệp vụ quản lý hồ sơ, mức lương và phân bổ cơ sở của nhân viên.
/// </summary>
public class EmployeeAppService : ApplicationService, IEmployeeAppService
{
    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IDataFilter _dataFilter;

    public EmployeeAppService(
        IRepository<Employee, Guid> employeeRepo,
        IDataFilter dataFilter)
    {
        _employeeRepo = employeeRepo;
        _dataFilter = dataFilter;
    }

    // Lấy danh sách nhân viên đang hoạt động (lọc theo cơ sở nếu có)
    public async Task<List<EmployeeDto>> GetListAsync(Guid? branchId = null)
    {
        try
        {
            var employees = (await _employeeRepo.GetListAsync(e =>
                e.IsActive &&
                (!branchId.HasValue || e.BranchId == branchId.Value) &&
                (e.Position == StaffPosition.BranchManager ||
                 e.Position == StaffPosition.FrontStaff ||
                 e.Position == StaffPosition.KitchenStaff)))
                .OrderBy(e => e.Position)
                .ThenBy(e => e.EmployeeCode)
                .ToList();

            var result = new List<EmployeeDto>();
            for (var i = 0; i < employees.Count; i++)
            {
                result.Add(MapEmployee(employees[i]));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00001", $"Không tải được danh sách nhân viên: {ex.Message}");
        }
    }

    // Tạo mới nhân viên và tự sinh mã theo bộ phận
    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto input)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(input.FullName))
            {
                throw new AppBusinessException("EmployeeService:00002", "Vui lòng nhập họ tên nhân viên.");
            }
            if (input.IsMonthlySalary && input.BaseSalary <= 0)
            {
                throw new AppBusinessException("EmployeeService:00003", "Vui lòng nhập mức lương tháng.");
            }
            if (!input.IsMonthlySalary && input.HourlyRate <= 0)
            {
                throw new AppBusinessException("EmployeeService:00004", "Vui lòng nhập mức lương theo giờ.");
            }

            var branchId = input.BranchId.HasValue && input.BranchId.Value != Guid.Empty
                ? input.BranchId.Value
                : EmployeeDomainHelper.DefaultBranchId;

            var code = await GenerateNextEmployeeCodeAsync(input.Position);
            var entity = new Employee(
                GuidGenerator.Create(),
                Guid.NewGuid(),
                branchId,
                code,
                input.FullName.Trim(),
                input.Position)
            {
                ContractType = input.IsMonthlySalary ? ContractType.FullTime : input.ContractType,
                BaseSalary = input.IsMonthlySalary ? input.BaseSalary : 0,
                HourlyRate = input.IsMonthlySalary ? 0 : input.HourlyRate,
                HireDate = DateTime.Today,
                IsActive = true
            };

            await _employeeRepo.InsertAsync(entity, autoSave: true);
            return MapEmployee(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00005", $"Không thể tạo nhân viên: {ex.Message}");
        }
    }

    // Cập nhật thông tin và mức lương nhân viên
    public async Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeDto input)
    {
        try
        {
            var entity = await _employeeRepo.FindAsync(id)
                ?? throw new AppBusinessException("EmployeeService:00006", "Không tìm thấy nhân viên.");

            if (string.IsNullOrWhiteSpace(input.FullName))
            {
                throw new AppBusinessException("EmployeeService:00007", "Vui lòng nhập họ tên nhân viên.");
            }
            if (input.IsMonthlySalary && input.BaseSalary <= 0)
            {
                throw new AppBusinessException("EmployeeService:00008", "Vui lòng nhập mức lương tháng.");
            }
            if (!input.IsMonthlySalary && input.HourlyRate <= 0)
            {
                throw new AppBusinessException("EmployeeService:00009", "Vui lòng nhập mức lương theo giờ.");
            }

            entity.FullName = input.FullName.Trim();
            entity.Position = input.Position;
            if (input.BranchId.HasValue && input.BranchId.Value != Guid.Empty)
            {
                entity.BranchId = input.BranchId.Value;
            }
            entity.ContractType = input.IsMonthlySalary ? ContractType.FullTime : input.ContractType;
            entity.BaseSalary = input.IsMonthlySalary ? input.BaseSalary : 0;
            entity.HourlyRate = input.IsMonthlySalary ? 0 : input.HourlyRate;

            await _employeeRepo.UpdateAsync(entity, autoSave: true);
            return MapEmployee(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00010", $"Không thể cập nhật nhân viên: {ex.Message}");
        }
    }

    // Phân công hoặc điều chuyển nhân viên sang cơ sở khác
    public async Task<EmployeeDto> AssignBranchAsync(Guid id, AssignEmployeeBranchDto input)
    {
        try
        {
            if (input.BranchId == Guid.Empty)
            {
                throw new AppBusinessException("EmployeeService:00043", "Vui lòng chọn cơ sở hợp lệ.");
            }

            var entity = await _employeeRepo.FindAsync(id)
                ?? throw new AppBusinessException("EmployeeService:00044", "Không tìm thấy nhân viên.");

            entity.BranchId = input.BranchId;
            await _employeeRepo.UpdateAsync(entity, autoSave: true);
            return MapEmployee(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00045", $"Không thể phân công cơ sở: {ex.Message}");
        }
    }

    // Xóa mềm nhân viên
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var entity = await _employeeRepo.FindAsync(id)
                ?? throw new AppBusinessException("EmployeeService:00011", "Không tìm thấy nhân viên.");

            await _employeeRepo.DeleteAsync(entity, autoSave: true);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00012", $"Không thể xóa nhân viên: {ex.Message}");
        }
    }

    // Tự sinh mã nhân viên tiếp theo theo tiền tố bộ phận (QL/PV/BP)
    private async Task<string> GenerateNextEmployeeCodeAsync(StaffPosition position)
    {
        var prefix = position switch
        {
            StaffPosition.BranchManager => "QL",
            StaffPosition.FrontStaff => "PV",
            StaffPosition.KitchenStaff => "BP",
            _ => "NV"
        };

        using (_dataFilter.Disable<ISoftDelete>())
        {
            var existingCodes = (await _employeeRepo.GetListAsync())
                .Select(e => e.EmployeeCode)
                .Where(c => c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var maxNumber = 0;
            for (var i = 0; i < existingCodes.Count; i++)
            {
                var code = existingCodes[i];
                if (int.TryParse(code[prefix.Length..], out var num) && num > maxNumber)
                {
                    maxNumber = num;
                }
            }

            return $"{prefix}{maxNumber + 1:D3}";
        }
    }

    private static EmployeeDto MapEmployee(Employee e)
    {
        var isMonthly = EmployeeDomainHelper.IsMonthlyEmployee(e);
        return new EmployeeDto
        {
            Id = e.Id,
            BranchId = e.BranchId,
            EmployeeCode = e.EmployeeCode,
            FullName = e.FullName,
            Position = e.Position,
            PositionLabel = EmployeeDomainHelper.GetPositionLabel(e.Position),
            BaseSalary = e.BaseSalary,
            HourlyRate = e.HourlyRate,
            IsMonthlySalary = isMonthly,
            MonthlyPaidOffDays = isMonthly ? 4 : 0,
            IsActive = e.IsActive
        };
    }
}
