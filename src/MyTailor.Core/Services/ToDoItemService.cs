using Ardalis.GuardClauses;
using MyTailor.Core.Events;
using MyTailor.Core.RepositoryInterfaces;

namespace MyTailor.Core.Services
{
    public class ToDoItemService : IHandle<ToDoItemCompletedEvent>
    {
        public void Handle(ToDoItemCompletedEvent domainEvent)
        {
            Guard.Against.Null(domainEvent, nameof(domainEvent));

            // Do Nothing
        }
    }
}
