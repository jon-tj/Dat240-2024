using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Pictify.Features.Users.Application.Events;
using Pictify.Features.Users.Data;
using Pictify.Features.Users.Domain;
using Pictify.SharedKernel;

namespace Pictify.Tests.Features.Users;

/// <summary>
/// Unit tests for the user management features.
/// </summary>
/// <remarks>
/// This class contains unit tests for various user-related functionalities such as creating a user, 
/// saving changes to the database, publishing domain events, and ensuring correct password hashing. 
/// It uses mocking and an in-memory database for testing purposes.
/// </remarks>
public class UserTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<IValidator<UnvalidatedPassword>> _passwordValidatorMock = new();
    private readonly Mock<IValidator<UnvalidatedUsername>> _usernameValidatorMock = new();
    private readonly Mock<IValidator<UnvalidatedEmail>> _emailValidatorMock = new();
    private readonly IEnumerable<IValidator<UnvalidatedPassword>> _passwordValidators;
    private readonly IEnumerable<IValidator<UnvalidatedUsername>> _usernameValidators;
    private readonly IEnumerable<IValidator<UnvalidatedEmail>> _emailValidators;
    
    public UserTests()
    {
        // Mock the password validator to always return always return a successful result
        _passwordValidatorMock
            .Setup(v => v.Validate(It.IsAny<UnvalidatedPassword>()))
            .Returns(Result.Ok());

        _passwordValidators = new List<IValidator<UnvalidatedPassword>> 
        { 
            _passwordValidatorMock.Object 
        };
        
        _usernameValidatorMock
            .Setup(v => v.Validate(It.IsAny<UnvalidatedUsername>()))
            .Returns(Result.Ok());
        
        _usernameValidators = new List<IValidator<UnvalidatedUsername>>
        {
            _usernameValidatorMock.Object
        };
        
        _emailValidatorMock
            .Setup(v => v.Validate(It.IsAny<UnvalidatedEmail>()))
            .Returns(Result.Ok());
        
        _emailValidators = new List<IValidator<UnvalidatedEmail>>
        {
            _emailValidatorMock.Object
        };
    }
    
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

    private User CreateUser() => CreateUser("testuser", "test@example.com", "password123");
    
    private User CreateUser(string username, string email, string password) 
    {
        var usernameResult = Username.Create(username, _usernameValidators);
        var passwordResult = RawPassword.Create(password, _passwordValidators);
        var emailResult = Email.Create(email, _emailValidators);
        var hash = HashedPassword.Create(passwordResult.Value);
        return new User(usernameResult.Value, emailResult.Value, hash);
    }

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
        Assert.Equal(user.HashedPassword, savedUser.HashedPassword);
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
        var username = Username.CreateUnsafe("testuser");
        var email = Email.CreateUnsafe("test@test.com");
        var password = RawPassword.Create("password123", _passwordValidators).Value;
        var user = new User(username, email, HashedPassword.Create(password));

        // Assert
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.Equal(Guid.Empty, user.ActiveGameId);
        Assert.NotEqual(default, user.Id);
        Assert.Single(user.DomainEvents);
        Assert.IsType<UserCreatedEvent>(user.DomainEvents.First());
    }

    [Fact]
    public void User_WhenCreated_ShouldHashPassword()
    {
        // Arrange
        var password = RawPassword.Create("password123", _passwordValidators).Value;
        var wrongPassword = RawPassword.Create("wrongpassword", _passwordValidators).Value;
        var hashedPassword = HashedPassword.Create(password);

        // Act
        var user = new User(Username.CreateUnsafe("testuser"), Email.CreateUnsafe("test@example.com"), hashedPassword);
        
        // Assert
        Assert.Equal(hashedPassword, user.HashedPassword);
        Assert.False(user.HashedPassword.Verify(wrongPassword));
        Assert.True(user.HashedPassword.Verify(password));
    }
}