namespace PeluAR.Application.Schedules;

public sealed record CreateScheduleRequest(Guid BranchId, Guid? ProfessionalId, string DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);
