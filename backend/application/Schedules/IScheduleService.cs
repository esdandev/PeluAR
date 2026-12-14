namespace PeluAR.Application.Schedules;

public interface IScheduleService
{
    Task<IReadOnlyList<ScheduleResponse>> ListAsync(Guid? branchId, Guid? professionalId, CancellationToken cancellationToken = default);
    Task<ScheduleResponse> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ScheduleResponse> CreateAsync(CreateScheduleRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ScheduleResponse>> ReplaceProfessionalAsync(Guid professionalId, ReplaceProfessionalSchedulesRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
