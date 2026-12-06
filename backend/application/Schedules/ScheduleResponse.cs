namespace PeluAR.Application.Schedules;

public sealed record ScheduleResponse(Guid Id, Guid BranchId, Guid? ProfessionalId, string DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
