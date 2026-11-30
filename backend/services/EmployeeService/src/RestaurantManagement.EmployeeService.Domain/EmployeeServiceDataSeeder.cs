using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace RestaurantManagement.EmployeeService;

/// <summary>
/// Seeds default shift templates, sample employees, and current-week schedules.
/// </summary>
public class EmployeeServiceDataSeeder : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<ShiftTemplate, Guid> _shiftTemplateRepo;
    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IRepository<WeeklySchedule, Guid> _scheduleRepo;
    private readonly IGuidGenerator _guidGenerator;

    public EmployeeServiceDataSeeder(
        IRepository<ShiftTemplate, Guid> shiftTemplateRepo,
        IRepository<Employee, Guid> employeeRepo,
        IRepository<WeeklySchedule, Guid> scheduleRepo,
        IGuidGenerator guidGenerator)
    {
        _shiftTemplateRepo = shiftTemplateRepo;
        _employeeRepo = employeeRepo;
        _scheduleRepo = scheduleRepo;
        _guidGenerator = guidGenerator;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        var branchId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        var templates = await _shiftTemplateRepo.GetListAsync();
        if (templates.Count == 0)
        {
            templates =
            [
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ca sáng", new TimeSpan(8, 0, 0), new TimeSpan(14, 0, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ca chiều", new TimeSpan(14, 0, 0), new TimeSpan(20, 0, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ca tối", new TimeSpan(17, 0, 0), new TimeSpan(22, 30, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Full-time", new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ngày nghỉ", TimeSpan.Zero, TimeSpan.Zero)
            ];
            await _shiftTemplateRepo.InsertManyAsync(templates, autoSave: true);
        }

        var employees = await _employeeRepo.GetListAsync();
        if (employees.Count == 0)
        {
            employees =
            [
                CreateEmployee(branchId, "NV001", "Lê Thu Hương", StaffPosition.BranchManager, ContractType.FullTime),
                CreateEmployee(branchId, "NV002", "Nguyễn Minh Anh", StaffPosition.FrontStaff, ContractType.FullTime),
                CreateEmployee(branchId, "NV003", "Phạm Gia Huy", StaffPosition.FrontStaff, ContractType.PartTime),
                CreateEmployee(branchId, "NV004", "Vũ Ngọc Linh", StaffPosition.FrontStaff, ContractType.FullTime),
                CreateEmployee(branchId, "NV005", "Trần Quốc Bảo", StaffPosition.KitchenStaff, ContractType.FullTime),
                CreateEmployee(branchId, "NV006", "Đỗ Hoàng Nam", StaffPosition.KitchenStaff, ContractType.PartTime)
            ];
            await _employeeRepo.InsertManyAsync(employees, autoSave: true);
        }

        if (await _scheduleRepo.GetCountAsync() == 0)
        {
            var today = DateTime.Today;
            var diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            var monday = today.AddDays(-diff);

            var morning = templates.First(t => t.Name == "Ca sáng");
            var afternoon = templates.First(t => t.Name == "Ca chiều");
            var evening = templates.First(t => t.Name == "Ca tối");
            var fullTime = templates.First(t => t.Name == "Full-time");
            var dayOff = templates.First(t => t.Name == "Ngày nghỉ");

            var seeded = new List<WeeklySchedule>();
            for (var i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                for (var d = 0; d < 7; d++)
                {
                    var isOff = (d == (i + 5) % 7);
                    var tpl = isOff
                        ? dayOff
                        : emp.Position == StaffPosition.BranchManager
                            ? fullTime
                            : (d + i) % 3 == 0 ? morning : (d + i) % 3 == 1 ? afternoon : evening;

                    seeded.Add(WeeklyScheduleFactory.Create(
                        _guidGenerator.Create(),
                        branchId,
                        emp.Id,
                        tpl.Id,
                        monday.AddDays(d),
                        tpl.StartTime,
                        tpl.EndTime,
                        isOff ? ScheduleStatus.Cancelled : ScheduleStatus.Scheduled,
                        isOff ? "Nghỉ tuần theo lịch" : null));
                }
            }

            await _scheduleRepo.InsertManyAsync(seeded, autoSave: true);
        }
    }

    private Employee CreateEmployee(
        Guid branchId,
        string code,
        string fullName,
        StaffPosition position,
        ContractType contractType)
    {
        return new Employee(_guidGenerator.Create(), Guid.NewGuid(), branchId, code, fullName, position)
        {
            ContractType = contractType,
            HireDate = DateTime.Today.AddMonths(-6),
            IsActive = true
        };
    }
}

public static class WeeklyScheduleFactory
{
    public static WeeklySchedule Create(
        Guid id,
        Guid branchId,
        Guid employeeId,
        Guid shiftTemplateId,
        DateTime workDate,
        TimeSpan startTime,
        TimeSpan endTime,
        ScheduleStatus status,
        string? note)
    {
        var entity = (WeeklySchedule)Activator.CreateInstance(typeof(WeeklySchedule), nonPublic: true)!;
        typeof(WeeklySchedule).GetProperty(nameof(WeeklySchedule.Id))!.SetValue(entity, id);
        entity.BranchId = branchId;
        entity.EmployeeId = employeeId;
        entity.ShiftTemplateId = shiftTemplateId;
        entity.WorkDate = workDate.Date;
        entity.StartTime = startTime;
        entity.EndTime = endTime;
        entity.Status = status;
        entity.Note = note;
        return entity;
    }
}
