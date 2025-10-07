using Application.Commons.Result;
using MediatR;

namespace Application.Commons.Interfaces.CQRS;

public interface IValidatable
{
    (bool IsValid, string ErrorMessage) Validate() => (true, string.Empty);
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IValidatable;

public interface ICommandHandler<in TCommand, TResult> : IRequestHandler<TCommand, Result<TResult>>
    where TCommand : ICommand<TResult>;