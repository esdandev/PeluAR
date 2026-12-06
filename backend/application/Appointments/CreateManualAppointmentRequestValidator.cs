using FluentValidation;

namespace PeluAR.Application.Appointments;

public sealed class CreateManualAppointmentRequestValidator : AbstractValidator<CreateManualAppointmentRequest>
{
    public CreateManualAppointmentRequestValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.ServiceId).NotEmpty().WithMessage("El servicio es obligatorio.");
        RuleFor(x => x.ProfessionalId).NotEmpty().WithMessage("El profesional es obligatorio.");
        RuleFor(x => x.StartAt).NotEqual(default(DateTimeOffset)).WithMessage("El horario es obligatorio.");
        RuleFor(x => x.ClientId)
            .NotEqual(Guid.Empty)
            .When(x => x.ClientId.HasValue)
            .WithMessage("El cliente no es válido.");

        When(x => x.ClientId is null, () =>
        {
            RuleFor(x => x.ClientName)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");
            RuleFor(x => x.ClientPhone)
                .NotEmpty().WithMessage("El teléfono es obligatorio.")
                .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
                .Must(x => x != null && x.Any(char.IsDigit)).WithMessage("El teléfono no es válido.");
        });
    }
}
