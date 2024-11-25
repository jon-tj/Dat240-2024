using System;
using System.Collections.Generic;

namespace Pictify.SharedKernel
{
    public interface IBaseEntity<T> where T : struct
    {
        T Id { get; set; }
        IReadOnlyList<IDomainEvent> DomainEvents { get; }
        void AddDomainEvent(IDomainEvent domainEvent);
        void ClearDomainEvents();
    }
}
