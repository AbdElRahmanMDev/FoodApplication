using Application.Common.Results;
using MediatR;

namespace Application.Messaging;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{

}
public interface ICommand : IRequest<Result>
{
}
