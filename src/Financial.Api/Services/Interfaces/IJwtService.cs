namespace Financial.Api.Services.Interfaces;

public interface IJwtService
{
    JwtTokenResult GenerateToken(string userId, string email, string role);
}

public record JwtTokenResult(string AccessToken, DateTime ExpiresAt);