namespace PeluAR.Application.Appointments;

public sealed record MetricComparison(decimal Current, decimal Previous, decimal? PercentChange);

public sealed record AppointmentSummaryResponse(
    DateOnly Date,
    MetricComparison Total,
    MetricComparison Confirmed,
    MetricComparison AttendedClients,
    MetricComparison Cancelled,
    MetricComparison AttendedRevenue);
