using System;
using FluentValidation;
using MediatR;

namespace Application.Core;
// this behavior will be added to the MediatR pipeline to validate requests
// step by step it does the following:
// 1. it checks if there is a validator for the request
// 2. if there is no validator, it simply calls the next delegate in the pipeline
// 3. if there is a validator, it validates the request
// 4. if the validation fails, it throws a ValidationException
// 5. if the validation succeeds, it calls the next delegate in the pipeline
// we can register this behavior in Program.cs
// builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
// this will ensure that every request going through MediatR will be validated if there is a corresponding validator
public class ValidationBehavior<TRequest, TResponse>(IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validator == null) return await next();

        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        return await next();
    }
}