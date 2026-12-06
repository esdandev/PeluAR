using FluentValidation;

namespace PeluAR.Application.Appointments;

public sealed class AdminRescheduleAppointmentRequestValidator : AbstractValidator<AdminRescheduleAppointmentRequest>
{
    public AdminRescheduleAppointmentRequestValidator()
    {
        RuleFor(x => x.StartAt).NotEqual(default(DateTimeOffset)).WithMessage("El horario es obligatorio.");
        RuleFor(x => x.ProfessionalId)
            .NotEqual(Guid.Empty)
            .When(x => x.ProfessionalId.HasValue)
            .WithMessage("El profesional no es válido.");
    }
}
