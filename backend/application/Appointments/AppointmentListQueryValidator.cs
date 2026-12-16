using FluentValidation;

namespace PeluAR.Application.Appointments;

public sealed class AppointmentListQueryValidator : AbstractValidator<AppointmentListQuery>
{
    public AppointmentListQueryValidator()
    {
        RuleFor(x => x.Offset).GreaterThanOrEqualTo(0).WithMessage("El desplazamiento debe ser mayor o igual a cero.");
        RuleFor(x => x.Limit).InclusiveBetween(1, 100).WithMessage("El límite debe estar entre 1 y 100.");
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.Date).NotEqual(default(DateOnly)).WithMessage("La fecha es obligatoria.");
        RuleFor(x => x.Date).LessThan(new DateOnly(9999, 12, 31)).WithMessage("La fecha no es válida.");
        RuleFor(x => x.ProfessionalId)
            .NotEqual(Guid.Empty)
            .When(x => x.ProfessionalId.HasValue)
            .WithMessage("El profesional no es válido.");
        RuleFor(x => x.Status)
            .Must(x => string.IsNullOrWhiteSpace(x) || AppointmentMapper.TryParseApiStatus(x, out _))
            .WithMessage("El estado no es válido.");
    }
}
