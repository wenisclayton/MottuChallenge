using MediatR;

namespace MottuChallenge.Application.Common
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
}

