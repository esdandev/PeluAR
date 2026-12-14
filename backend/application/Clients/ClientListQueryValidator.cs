using FluentValidation;

namespace PeluAR.Application.Clients;

public sealed class ClientListQueryValidator : AbstractValidator<ClientListQuery>
{
    public ClientListQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("La búsqueda no puede superar los 100 caracteres.");
        RuleFor(x => x.Offset).GreaterThanOrEqualTo(0).WithMessage("El desplazamiento debe ser mayor o igual a cero.");
        RuleFor(x => x.Limit).InclusiveBetween(1, 100).WithMessage("El límite debe estar entre 1 y 100.");
    }
}
