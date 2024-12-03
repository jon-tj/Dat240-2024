using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Tests.Features.Users;

public class UserTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private UserContext CreateInMemoryUserContext()
    {
        var options = new DbContextOptionsBuilder<UserContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;
        
        var context = new UserContext(options, _mediatorMock.Object);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
        
        return context;
    }

    private static User CreateUser() => new ("John Doe", "password", "example@example.com");

    [Fact]
    public async Task SaveChangesAsync_WhenCalled_ShouldSaveUserToDatabase()
    {
        // Arrange
        await using var context = CreateInMemoryUserContext();
        var user = CreateUser();
        
        // Act
        context.Users.Add(user);
        await context.SaveChangesAsync();
        
        // Assert
        var savedUser = await context.Users.FindAsync(user.Id);
        Assert.NotNull(savedUser);
        Assert.Equal(user.UserName, savedUser.UserName);
        Assert.Equal(user.PasswordHash, savedUser.PasswordHash);
        Assert.Equal(user.Email, savedUser.Email);
    }

    [Fact] //(Im not sure bout this part, will look into after my exam! lmk if its urgent!! )
    public async Task SaveChangesAsync_WhenCalled_ShouldPublishDomainEvents()
    {
        // Arrange
        await using var context = CreateInMemoryUserContext();
        var user = CreateUser();

        // Add the domain event
        var domainEvent = new Mock<IDomainEvent>();
        user.AddDomainEvent(domainEvent.Object);
        context.Users.Add(user);

        // Act
        await context.SaveChangesAsync();

        // Assert
        _mediatorMock.Verify(x => x.Publish(domainEvent.Object, default), Times.Once);
    }
    
    [Fact]
    public async Task SaveChangesAsync_WhenCalled_ShouldClearDomainEvents()
    {
        // Arrange
        await using var context = CreateInMemoryUserContext();
        var user = CreateUser();

        // Add the domain event
        var domainEvent = new Mock<IDomainEvent>();
        user.AddDomainEvent(domainEvent.Object);
        context.Users.Add(user);

        // Act
        await context.SaveChangesAsync();

        // Assert
        Assert.Empty(user.DomainEvents);
    }
    [Fact]
    public async Task WhenCreatingUser_ShouldPublishUserCreatedEvent()
    {
        // Arrange
        await using var context = CreateInMemoryUserContext();
        var user = CreateUser();

        // Act
        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Assert
        _mediatorMock.Verify(
            x => x.Publish(
                It.Is<IDomainEvent>(e => e.GetType() == typeof(UserCreatedEvent) && 
                                         ((UserCreatedEvent)e).User.Username == user.UserName),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}

