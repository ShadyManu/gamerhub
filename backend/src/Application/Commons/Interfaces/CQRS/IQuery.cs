using Application.Commons.Result;
using MediatR;

namespace Application.Commons.Interfaces.CQRS;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>, IValidatable;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;