using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Attendance;

public sealed class WorkScheduleRestDay : AuditableEntity
{
    private WorkScheduleRestDay()
    {
    }

    private WorkScheduleRestDay(Guid workScheduleId, DayOfWeek dayOfWeek)
    {
        WorkScheduleId = workScheduleId;
        DayOfWeek = dayOfWeek;
    }

    public Guid WorkScheduleId { get; private set; }

    public DayOfWeek DayOfWeek { get; private set; }

    public static WorkScheduleRestDay Create(Guid workScheduleId, DayOfWeek dayOfWeek)
    {
        if (workScheduleId == Guid.Empty)
        {
            throw new ArgumentException("Work schedule id is required.", nameof(workScheduleId));
        }

        return new WorkScheduleRestDay(workScheduleId, dayOfWeek);
    }
}
