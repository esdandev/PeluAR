using FluentValidation;

namespace PeluAR.Application.Schedules;

public sealed class CreateScheduleRequestValidator : AbstractValidator<CreateScheduleRequest>
{
    public CreateScheduleRequestValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.ProfessionalId)
            .Must(x => x != Guid.Empty)
            .When(x => x.ProfessionalId.HasValue)
            .WithMessage("El profesional no es válido.");
        RuleFor(x => x.DayOfWeek)
            .NotEmpty().WithMessage("El día es obligatorio.")
            .Must(x => Enum.GetNames<DayOfWeek>().Any(name => string.Equals(name, x.Trim(), StringComparison.OrdinalIgnoreCase)))
            .WithMessage("El día no es válido.");
        RuleFor(x => x.EndTime)
            .Must((request, endTime) => endTime > request.StartTime)
            .WithMessage("La hora de fin debe ser posterior a la de inicio.");
    }
}
