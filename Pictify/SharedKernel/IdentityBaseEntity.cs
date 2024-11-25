using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using Pictify.SharedKernel;

namespace Pictify.SharedKernel;

//Created this to add domain events to the identity system(IdentityUser dont have domain events)
    public class IdentityBaseEntity : IdentityUser<Guid>, IBaseEntity<Guid> 
    {
        private readonly List<IDomainEvent> _domainEvents = [];

    
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;

        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }

