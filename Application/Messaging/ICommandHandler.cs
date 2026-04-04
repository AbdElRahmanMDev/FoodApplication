using Application.Common.Results;
using MediatR;

namespace Application.Messaging
{
    public interface ICommandHandler<TCommand, TResponse>
     : IRequestHandler<TCommand, Result<TResponse>>
     where TCommand : ICommand<TResponse>
    {
    }

}
