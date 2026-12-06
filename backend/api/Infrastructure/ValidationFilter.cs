using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PeluAR.Api.Contracts;

namespace PeluAR.Api.Infrastructure;

public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, List<string>>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            var result = await ValidateAsync(argument, context.HttpContext.RequestServices, context.HttpContext.RequestAborted);
            foreach (var failure in result.Errors)
            {
                var property = JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName);
                if (!errors.TryGetValue(property, out var messages))
                    errors[property] = messages = [];
                messages.Add(failure.ErrorMessage);
            }
        }

        if (errors.Count == 0)
        {
            await next();
            return;
        }

        var problem = new ValidationProblemDetails(errors.ToDictionary(x => x.Key, x => x.Value.ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Solicitud inválida",
            Detail = "Revisá los datos ingresados.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["code"] = ErrorCodes.ValidationError;

        context.Result = new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" }
        };
    }

    private static async Task<ValidationResult> ValidateAsync(object argument, IServiceProvider services, CancellationToken cancellationToken)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
        if (services.GetService(validatorType) is not IValidator validator) return new ValidationResult();

        var contextType = typeof(ValidationContext<>).MakeGenericType(argument.GetType());
        var validationContext = (IValidationContext)Activator.CreateInstance(contextType, argument)!;
        return await validator.ValidateAsync(validationContext, cancellationToken);
    }
}
