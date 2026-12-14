namespace PeluAR.Application.Availability;

public sealed class HolidayProviderException(Exception innerException) : Exception("Holiday provider unavailable.", innerException);
