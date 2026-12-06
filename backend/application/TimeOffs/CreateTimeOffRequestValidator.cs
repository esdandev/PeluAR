using FluentValidation;

namespace PeluAR.Application.TimeOffs;

public sealed class CreateTimeOffRequestValidator : AbstractValidator<CreateTimeOffRequest>
{
    public CreateTimeOffRequestValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("La sucursal es obligatoria.");
        RuleFor(x => x.ProfessionalId)
            .Must(x => x != Guid.Empty)
            .When(x => x.ProfessionalId.HasValue)
            .WithMessage("El profesional no es válido.");
        RuleFor(x => x.EndAt)
            .Must((request, endAt) => endAt > request.StartAt)
            .WithMessage("La fecha de fin debe ser posterior a la de inicio.");
        RuleFor(x => x.Reason)
            .MaximumLength(200).WithMessage("El motivo no puede superar los 200 caracteres.");
    }
}
