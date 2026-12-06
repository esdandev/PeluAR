using FluentValidation;

namespace PeluAR.Application.Appointments;

public sealed class ClientCancelAppointmentRequestValidator : AbstractValidator<ClientCancelAppointmentRequest>
{
    public ClientCancelAppointmentRequestValidator()
    {
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
            .Must(x => x != null && x.Any(char.IsDigit)).WithMessage("El teléfono no es válido.");
    }
}
