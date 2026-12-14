using FluentValidation;

namespace PeluAR.Application.Schedules;

public sealed class ReplaceProfessionalSchedulesRequestValidator : AbstractValidator<ReplaceProfessionalSchedulesRequest>
{
    public ReplaceProfessionalSchedulesRequestValidator()
    {
        RuleFor(x => x.Schedules).NotNull().WithMessage("Los horarios son obligatorios.");
        RuleForEach(x => x.Schedules).NotNull().WithMessage("El horario no puede estar vacío.").ChildRules(schedule =>
        {
            schedule.RuleFor(x => x.DayOfWeek).Must(day => day is not null && Enum.GetNames<DayOfWeek>().Any(name => string.Equals(name, day.Trim(), StringComparison.OrdinalIgnoreCase))).WithMessage("El día no es válido.");
            schedule.RuleFor(x => x.StartTime).NotNull().WithMessage("La hora de inicio es obligatoria.");
            schedule.RuleFor(x => x.EndTime).NotNull().WithMessage("La hora de fin es obligatoria.").Must((item, end) => end is null || item.StartTime is null || end > item.StartTime).WithMessage("La hora de fin debe ser posterior a la de inicio.");
        });
        RuleFor(x => x.Schedules).Must(schedules => schedules is null || schedules.Where(x => x is not null).GroupBy(x => x.DayOfWeek?.Trim(), StringComparer.OrdinalIgnoreCase).All(group =>
        {
            var sorted = group.OrderBy(x => x.StartTime).ToArray();
            return !sorted.Zip(sorted.Skip(1)).Any(pair => pair.First.EndTime > pair.Second.StartTime);
        })).WithMessage("Los horarios del mismo día no pueden superponerse.");
    }
}
