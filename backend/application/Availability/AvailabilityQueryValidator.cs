using FluentValidation;

namespace PeluAR.Application.Availability;

public sealed class AvailabilityQueryValidator : AbstractValidator<AvailabilityQuery>
{
    public AvailabilityQueryValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.ServiceId).NotEmpty().WithMessage("El servicio es obligatorio.");
        RuleFor(x => x.ProfessionalId).NotEmpty().WithMessage("El profesional es obligatorio.");
        RuleFor(x => x.Date).NotEqual(default(DateOnly)).WithMessage("La fecha es obligatoria.");
        RuleFor(x => x.Date).LessThan(new DateOnly(9999, 12, 31)).WithMessage("La fecha no es válida.");
    }
}
