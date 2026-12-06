using FluentValidation;

namespace PeluAR.Application.Professionals;

public sealed class UpdateProfessionalRequestValidator : AbstractValidator<UpdateProfessionalRequest>
{
    public UpdateProfessionalRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El nombre del profesional es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");
        RuleFor(x => x.ServiceIds).NotNull().WithMessage("Los servicios son obligatorios.");
        RuleForEach(x => x.ServiceIds).NotEmpty().WithMessage("El servicio no es válido.");
    }
}
