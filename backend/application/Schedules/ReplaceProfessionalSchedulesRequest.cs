namespace PeluAR.Application.Schedules;

public sealed record ProfessionalScheduleInput(string DayOfWeek, TimeOnly? StartTime, TimeOnly? EndTime);
public sealed record ReplaceProfessionalSchedulesRequest(IReadOnlyList<ProfessionalScheduleInput> Schedules);
