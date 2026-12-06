using FluentValidation;

namespace PeluAR.Application.Clients;

public sealed class UpdateClientRequestValidator : AbstractValidator<UpdateClientRequest>
{
    public UpdateClientRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
            .Must(x => x != null && x.Any(char.IsDigit)).WithMessage("El teléfono no es válido.");
        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Las notas no pueden superar los 1000 caracteres.");
    }
}
