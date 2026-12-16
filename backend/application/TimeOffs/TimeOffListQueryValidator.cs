using FluentValidation;

namespace PeluAR.Application.TimeOffs;

public sealed class TimeOffListQueryValidator : AbstractValidator<TimeOffListQuery>
{
    public TimeOffListQueryValidator()
    {
        RuleFor(x => x.BranchId).NotEqual(Guid.Empty).When(x => x.BranchId.HasValue).WithMessage("La sucursal no es válida.");
        RuleFor(x => x.ProfessionalId).NotEqual(Guid.Empty).When(x => x.ProfessionalId.HasValue).WithMessage("El profesional no es válido.");
        RuleFor(x => x.Offset).GreaterThanOrEqualTo(0).WithMessage("El desplazamiento debe ser mayor o igual a cero.");
        RuleFor(x => x.Limit).InclusiveBetween(1, 100).WithMessage("El límite debe estar entre 1 y 100.");
    }
}
