namespace Watchtower.Application.Auth.Login;

public sealed record LoginResult(string AccessToken, DateTime ExpiresAtUtc, string RefreshToken);
