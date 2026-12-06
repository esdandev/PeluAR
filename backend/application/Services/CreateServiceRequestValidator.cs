using FluentValidation;

namespace PeluAR.Application.Services;

public sealed class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequest>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del servicio es obligatorio.")
            .MaximumLength(120).WithMessage("El nombre no puede superar los 120 caracteres.");
        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0).WithMessage("La duración debe ser mayor a cero.");
        RuleFor(x => x.BufferMinutes)
            .Must(x => x == 0 || x is >= 5 and <= 10)
            .WithMessage("El buffer debe ser 0 o estar entre 5 y 10 minutos.");
        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.");
    }
}
