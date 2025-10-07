using Application.Commons.Interfaces.CQRS;
using Application.Commons.Result;
using MediatR;

namespace Application.Commons.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not IValidatable validatable) return await next();
        
        var (isValid, errorMessage) = validatable.Validate();
        if (isValid) return await next();
        
        // Check if TResponse is Result<T>
        if (!typeof(TResponse).IsGenericType || typeof(TResponse).GetGenericTypeDefinition() != typeof(Result<>)) 
            return await next();
        
        var resultType = typeof(TResponse).GetGenericArguments()[0];
        var failureMethod = typeof(Result<>)
            .MakeGenericType(resultType)
            .GetMethod("ValidationFailure", [typeof(string)]);
        if (failureMethod == null)
            throw new InvalidOperationException($"Could not find ValidationFailure method for type {resultType}");

        return (TResponse)failureMethod.Invoke(null, [errorMessage])!;
    }
}