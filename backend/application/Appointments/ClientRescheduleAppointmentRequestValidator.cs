using FluentValidation;

namespace PeluAR.Application.Appointments;

public sealed class ClientRescheduleAppointmentRequestValidator : AbstractValidator<ClientRescheduleAppointmentRequest>
{
    public ClientRescheduleAppointmentRequestValidator()
    {
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
            .Must(x => x != null && x.Any(char.IsDigit)).WithMessage("El teléfono no es válido.");
        RuleFor(x => x.StartAt).NotEqual(default(DateTimeOffset)).WithMessage("El horario es obligatorio.");
        RuleFor(x => x.ProfessionalId)
            .NotEqual(Guid.Empty)
            .When(x => x.ProfessionalId.HasValue)
            .WithMessage("El profesional no es válido.");
    }
}
