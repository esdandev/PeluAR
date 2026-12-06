using PeluAR.Application.Appointments;

namespace PeluAR.Application.Clients;

public sealed record ClientDetailResponse(Guid Id, string FullName, string Phone, string? Notes, IReadOnlyList<AppointmentResponse> History);
