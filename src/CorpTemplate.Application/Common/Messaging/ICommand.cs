using MediatR;

namespace CorpTemplate.Application.Common.Messaging;

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
