using MyTailor.Core.SharedKernel;

namespace MyTailor.Core.RepositoryInterfaces
{
    public interface IHandle<T> where T : BaseDomainEvent
    {
        void Handle(T domainEvent);
    }
}