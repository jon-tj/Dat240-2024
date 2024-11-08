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
        // Arrange the mock objects
        var entity = new TestEntity();
        
        // Act
        var domainEvents = entity.DomainEvents;
        
        // Assert
        Assert.Empty(domainEvents);
    }
    
    [Fact]
    public void AddDomainEvent_WhenCalled_ShouldAddDomainEvent()
    {
        // Arrange the mock objects
        var entity = new TestEntity();
        var domainEvent = new Mock<IDomainEvent>().Object;
        
        // Act
        entity.AddDomainEvent(domainEvent);
        
        // Assert
        Assert.Contains(domainEvent, entity.DomainEvents);
    }
    
    [Fact]
    public void AddDomainEvent_WhenCalled_ShouldAddMultipleDomainEvents()
    {
        // Arrange the mock objects
        var entity = new TestEntity();
        var domainEvent1 = new Mock<IDomainEvent>().Object;
        var domainEvent2 = new Mock<IDomainEvent>().Object;
        
        // Act
        entity.AddDomainEvent(domainEvent1);
        entity.AddDomainEvent(domainEvent2);
        
        // Assert
        Assert.Contains(domainEvent1, entity.DomainEvents);
        Assert.Contains(domainEvent2, entity.DomainEvents);
    }
    
    [Fact]
    public void ClearDomainEvents_WhenCalled_ShouldClearDomainEvents()
    {
        // Arrange the mock objects
        var entity = new TestEntity();
        var domainEvent = new Mock<IDomainEvent>().Object;
        
        // Act
        entity.AddDomainEvent(domainEvent);
        entity.ClearDomainEvents();
        
        // Assert
        Assert.Empty(entity.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_WhenCalled_ShouldClearAllDomainEvents()
    {
        // Arrange the mock objects
        var entity = new TestEntity();
        var domainEvent1 = new Mock<IDomainEvent>().Object;
        var domainEvent2 = new Mock<IDomainEvent>().Object;
        
        // Act
        entity.AddDomainEvent(domainEvent1);
        entity.AddDomainEvent(domainEvent2);
        entity.ClearDomainEvents();
        
        // Assert
        Assert.Empty(entity.DomainEvents);
    }
}