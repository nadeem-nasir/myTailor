using MyTailor.Core.SharedKernel;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IDomainEventDispatcher
    {
        void Dispatch(BaseDomainEvent domainEvent);
    }
}