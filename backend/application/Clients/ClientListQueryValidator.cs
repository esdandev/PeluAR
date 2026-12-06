using FluentValidation;

namespace PeluAR.Application.Clients;

public sealed class ClientListQueryValidator : AbstractValidator<ClientListQuery>
{
    public ClientListQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(100).WithMessage("La búsqueda no puede superar los 100 caracteres.");
    }
}
