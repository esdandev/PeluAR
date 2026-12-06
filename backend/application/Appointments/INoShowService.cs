namespace PeluAR.Application.Appointments;

public interface INoShowService
{
    Task<int> MarkNoShowsAsync(CancellationToken cancellationToken = default);
}
