using Moq;
using Pictify.SharedKernel;

namespace Pictify.Tests.SharedKernel;

public class BaseEntityTests
{
    class TestEntity : BaseEntity<int>
    {
    }
    
    
    [Fact]
    public void BaseEntity_WhenCreated_ShouldHaveEmptyDomainEvents()
    {
        var entity = new TestEntity();
        
        var domainEvents = entity.DomainEvents;
        
        Assert.Empty(domainEvents);
    }
    
    [Fact]
    public void AddDomainEvent_WhenCalled_ShouldAddDomainEvent()
    {
        var entity = new TestEntity();
        var domainEvent = new Mock<IDomainEvent>().Object;
        
        entity.AddDomainEvent(domainEvent);
        
        Assert.Contains(domainEvent, entity.DomainEvents);
    }
    
    [Fact]
    public void AddDomainEvent_WhenCalled_ShouldAddMultipleDomainEvents()
    {
        var entity = new TestEntity();
        var domainEvent1 = new Mock<IDomainEvent>().Object;
        var domainEvent2 = new Mock<IDomainEvent>().Object;
        
        entity.AddDomainEvent(domainEvent1);
        entity.AddDomainEvent(domainEvent2);
        
        Assert.Contains(domainEvent1, entity.DomainEvents);
        Assert.Contains(domainEvent2, entity.DomainEvents);
    }
    
    [Fact]
    public void ClearDomainEvents_WhenCalled_ShouldClearDomainEvents()
    {
        var entity = new TestEntity();
        var domainEvent = new Mock<IDomainEvent>().Object;
        
        entity.AddDomainEvent(domainEvent);
        entity.ClearDomainEvents();
        
        Assert.Empty(entity.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_WhenCalled_ShouldClearAllDomainEvents()
    {
        var entity = new TestEntity();
        var domainEvent1 = new Mock<IDomainEvent>().Object;
        var domainEvent2 = new Mock<IDomainEvent>().Object;
        
        entity.AddDomainEvent(domainEvent1);
        entity.AddDomainEvent(domainEvent2);
        entity.ClearDomainEvents();
        
        Assert.Empty(entity.DomainEvents);
    }
}