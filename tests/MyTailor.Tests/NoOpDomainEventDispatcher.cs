using MyTailor.Core.RepositoryInterfaces;
using MyTailor.Core.SharedKernel;

namespace MyTailor.Tests
{
    public class NoOpDomainEventDispatcher : IDomainEventDispatcher
    {
        public void Dispatch(BaseDomainEvent domainEvent) { }
    }
}
