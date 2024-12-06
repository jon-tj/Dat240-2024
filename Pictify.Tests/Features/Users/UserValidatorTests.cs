using Pictify.Features.Users.Domain;
using Pictify.Features.Users.Domain.Validators;

namespace Pictify.Tests.Features.Users.Validators;

/// <summary>
/// Unit tests for the user validation logic.
/// </summary>
/// <remarks>
/// These tests validate the user input constraints for the username, email, and password fields. 
/// Each test checks the validation behavior of different validators, such as ensuring 
/// the email contains the "@" symbol, the password meets required length and character criteria, 
/// and the username meets the minimum length requirement.
/// </remarks>
public class UserValidatorTests
{
    private readonly EmailAtValidator _emailAtValidator;
    private readonly PasswordDigitValidator _passwordDigitValidator;
    private readonly PasswordLowercaseValidator _passwordLowercaseValidator;
    private readonly PasswordMinLenValidator _passwordMinLenValidator;
    private readonly PasswordUppercaseValidator _passwordUppercaseValidator;
    private readonly UsernameMinLenValidator _usernameMinLenValidator;

    public UserValidatorTests()
    {
        _emailAtValidator = new EmailAtValidator();
        _passwordDigitValidator = new PasswordDigitValidator();
        _passwordLowercaseValidator = new PasswordLowercaseValidator();
        _passwordMinLenValidator = new PasswordMinLenValidator();
        _passwordUppercaseValidator = new PasswordUppercaseValidator();
        _usernameMinLenValidator = new UsernameMinLenValidator();
    }

    [Fact]
    public void Validate_WhenEmailContainsAtSymbol_ShouldReturnSuccess()
    {
        var validEmail = new UnvalidatedEmail("test@example.com");

        var result = _emailAtValidator.Validate(validEmail);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenEmailDoesNotContainAtSymbol_ShouldReturnFailure()
    {
        var invalidEmail = new UnvalidatedEmail("testexample.com");

        var result = _emailAtValidator.Validate(invalidEmail);

        Assert.False(result.IsSuccess);
        Assert.Equal("Email must contain @", result.Errors[0].Message);
    }

    [Fact]
    public void Validate_WhenPasswordContainsDigit_ShouldReturnSuccess()
    {
        var validPassword = new UnvalidatedPassword("Password1");

        var result = _passwordDigitValidator.Validate(validPassword);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenPasswordDoesNotContainDigit_ShouldReturnFailure()
    {
        var invalidPassword = new UnvalidatedPassword("Password");

        var result = _passwordDigitValidator.Validate(invalidPassword);

        Assert.False(result.IsSuccess);
        Assert.Equal("Password must contain at least one number", result.Errors[0].Message);
    }

    [Fact]
    public void Validate_WhenPasswordContainsLowercase_ShouldReturnSuccess()
    {
        var validPassword = new UnvalidatedPassword("Password1");

        var result = _passwordLowercaseValidator.Validate(validPassword);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenPasswordDoesNotContainLowercase_ShouldReturnFailure()
    {
        var invalidPassword = new UnvalidatedPassword("PASSWORD1");

        var result = _passwordLowercaseValidator.Validate(invalidPassword);

        Assert.False(result.IsSuccess);
        Assert.Equal("Password must contain at least one lowercase letter", result.Errors[0].Message);
    }

    [Fact]
    public void Validate_WhenPasswordMeetsMinimumLength_ShouldReturnSuccess()
    {
        var validPassword = new UnvalidatedPassword("Password1");

        var result = _passwordMinLenValidator.Validate(validPassword);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenPasswordDoesNotMeetMinimumLength_ShouldReturnFailure()
    {
        var invalidPassword = new UnvalidatedPassword("Pass1");

        var result = _passwordMinLenValidator.Validate(invalidPassword);

        Assert.False(result.IsSuccess);
        Assert.Equal("Password must be at least 8 characters", result.Errors[0].Message);
    }

    [Fact]
    public void Validate_WhenPasswordContainsUppercase_ShouldReturnSuccess()
    {
        var validPassword = new UnvalidatedPassword("Password1");

        var result = _passwordUppercaseValidator.Validate(validPassword);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenPasswordDoesNotContainUppercase_ShouldReturnFailure()
    {
        var invalidPassword = new UnvalidatedPassword("password1");

        var result = _passwordUppercaseValidator.Validate(invalidPassword);

        Assert.False(result.IsSuccess);
        Assert.Equal("Password must contain at least one uppercase letter", result.Errors[0].Message);
    }

    [Fact]
    public void Validate_WhenUsernameMeetsMinimumLength_ShouldReturnSuccess()
    {
        var validUsername = new UnvalidatedUsername("testuser");

        var result = _usernameMinLenValidator.Validate(validUsername);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Validate_WhenUsernameDoesNotMeetMinimumLength_ShouldReturnFailure()
    {
        var invalidUsername = new UnvalidatedUsername("us");

        var result = _usernameMinLenValidator.Validate(invalidUsername);

        Assert.False(result.IsSuccess);
        Assert.Equal("Username must be at least 3 characters", result.Errors[0].Message);
    }
}