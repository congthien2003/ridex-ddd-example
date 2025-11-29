using System.Threading.Tasks;

namespace RideX.Domain.Events
{
    public interface IDomainEventDispatcher
    {
        Task PublishAsync(object @event);
    }
}
