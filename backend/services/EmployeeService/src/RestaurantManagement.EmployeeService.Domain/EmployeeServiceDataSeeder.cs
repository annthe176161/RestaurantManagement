using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Uow;

namespace RestaurantManagement.EmployeeService;

/// <summary>
/// Seeds default shift templates when none exist.
/// Employees and schedules are added manually by the manager.
/// </summary>
public class EmployeeServiceDataSeeder : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<ShiftTemplate, Guid> _shiftTemplateRepo;
    private readonly IGuidGenerator _guidGenerator;

    public EmployeeServiceDataSeeder(
        IRepository<ShiftTemplate, Guid> shiftTemplateRepo,
        IGuidGenerator guidGenerator)
    {
        _shiftTemplateRepo = shiftTemplateRepo;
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
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ca sáng", new TimeSpan(10, 0, 0), new TimeSpan(15, 0, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ca tối", new TimeSpan(17, 0, 0), new TimeSpan(22, 30, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Cả ngày", new TimeSpan(10, 0, 0), new TimeSpan(22, 30, 0)),
                new ShiftTemplate(_guidGenerator.Create(), branchId, "Ngày nghỉ", TimeSpan.Zero, TimeSpan.Zero)
            ];
            await _shiftTemplateRepo.InsertManyAsync(templates, autoSave: true);
        }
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
