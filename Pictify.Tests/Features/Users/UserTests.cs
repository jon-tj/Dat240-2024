using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Pictify.Features.Users.Application.Events;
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

    private static User CreateUser() => User.Create("John Doe", "password123", "john@example.com");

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
        Assert.Equal(user.Username, savedUser.Username);
        Assert.Equal(user.PasswordHash, savedUser.PasswordHash);
        Assert.Equal(user.Email, savedUser.Email);
    }

    [Fact]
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
        context.Users.Add(user);

        // Act
        await context.SaveChangesAsync();

        // Assert
        Assert.Empty(user.DomainEvents);
    }

    [Fact]
    public void User_WhenCreated_ShouldHaveCorrectInitialState()
    {
        // Arrange & Act
        var username = "testuser";
        var email = "test@example.com";
        var password = "password123";
        var user = User.Create(username, password, email);

        // Assert
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.NotEmpty(user.PasswordHash);
        Assert.Equal(Guid.Empty, user.ActiveGameId);
        Assert.NotEqual(default, user.Id);
        Assert.Single(user.DomainEvents);
        Assert.IsType<UserCreatedEvent>(user.DomainEvents.First());
    }

    [Fact]
    public void User_WhenCreated_ShouldHashPassword()
    {
        // Arrange
        var password = "password123";
        var user = User.Create("testuser", password, "test@example.com");

        // Act & Assert
        Assert.True(user.VerifyPassword(password));
        Assert.False(user.VerifyPassword("wrongpassword"));
    }
}