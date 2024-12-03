namespace Pictify.Features.Users.Application.Configuration;

public interface IJwtSettings
{
    string Key { get; }
    string Issuer { get; }
    string Audience { get; }
    TimeSpan ExpirationTime { get; }
}