using System.Threading.Tasks;
using MottuChallenge.Domain.Events;

namespace MottuChallenge.Domain.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T @event) where T : IDomainEvent;
    }
}

