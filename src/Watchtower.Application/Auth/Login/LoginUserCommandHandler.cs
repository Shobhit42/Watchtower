using MediatR;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Auth.Login;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResult>
{
    private readonly IAppUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenGenerator _tokens;
    private readonly IRefreshTokenGenerator _refreshTokens;
    private readonly IRefreshTokenRepository _refreshTokenStore;
    private readonly TimeProvider _clock;

    public LoginUserCommandHandler(
        IAppUserRepository users,
        IPasswordHasher passwordHasher,
        IAccessTokenGenerator tokens,
        IRefreshTokenGenerator refreshTokens,
        IRefreshTokenRepository refreshTokenStore,
        TimeProvider clock)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
        _refreshTokens = refreshTokens;
        _refreshTokenStore = refreshTokenStore;
        _clock = clock;
    }

    public async Task<LoginResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null)
        {
            _passwordHasher.Hash(request.Password);   // same slow work as Verify, so timing gives nothing away
            throw new InvalidCredentialsException();
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        var accessToken = _tokens.Generate(user);
        var refreshToken = _refreshTokens.Generate();
        var now = _clock.GetUtcNow().UtcDateTime;

        await _refreshTokenStore.AddAsync(
            RefreshToken.Create(
                userId: user.Id,
                familyId: Guid.NewGuid(),   // a new login starts a new family
                tokenHash: _refreshTokens.Hash(refreshToken),
                createdAtUtc: now,
                expiresAtUtc: now + RefreshToken.Lifetime),
            cancellationToken);

        return new LoginResult(accessToken.Value, accessToken.ExpiresAtUtc, refreshToken);
    }
}
