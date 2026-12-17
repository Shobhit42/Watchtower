using MediatR;
using Watchtower.Application.Auth.Login;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Auth.Refresh;

public sealed class RefreshSessionCommandHandler : IRequestHandler<RefreshSessionCommand, LoginResult>
{
    private readonly IRefreshTokenRepository _refreshTokenStore;
    private readonly IRefreshTokenGenerator _refreshTokens;
    private readonly IAppUserRepository _users;
    private readonly IAccessTokenGenerator _tokens;
    private readonly TimeProvider _clock;

    public RefreshSessionCommandHandler(
        IRefreshTokenRepository refreshTokenStore,
        IRefreshTokenGenerator refreshTokens,
        IAppUserRepository users,
        IAccessTokenGenerator tokens,
        TimeProvider clock)
    {
        _refreshTokenStore = refreshTokenStore;
        _refreshTokens = refreshTokens;
        _users = users;
        _tokens = tokens;
        _clock = clock;
    }

    public async Task<LoginResult> Handle(RefreshSessionCommand request, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var current = await _refreshTokenStore.GetByHashAsync(
            _refreshTokens.Hash(request.RefreshToken), cancellationToken);

        // 1 and 2: unknown or cancelled
        if (current is null || current.RevokedAtUtc is not null)
            throw new InvalidRefreshTokenException();

        // 3: already used, so two people may have it
        if (current.UsedAtUtc is not null)
            return await SoundTheAlarm(current.FamilyId, now);

        // 4: expired
        if (!current.IsActive(now))
            throw new InvalidRefreshTokenException();

        var user = await _users.GetByIdAsync(current.UserId, cancellationToken)
            ?? throw new InvalidRefreshTokenException();

        // 5: swap the old token for a new one in the same family
        current.MarkUsed(now);
        var newToken = _refreshTokens.Generate();
        var replacement = RefreshToken.Create(
            userId: current.UserId,
            familyId: current.FamilyId,
            tokenHash: _refreshTokens.Hash(newToken),
            createdAtUtc: now,
            expiresAtUtc: now + RefreshToken.Lifetime);

        if (!await _refreshTokenStore.TryRotateAsync(current, replacement, cancellationToken))
            return await SoundTheAlarm(current.FamilyId, now);   // another request used it a moment ago

        var accessToken = _tokens.Generate(user);
        return new LoginResult(accessToken.Value, accessToken.ExpiresAtUtc, newToken);
    }

    private async Task<LoginResult> SoundTheAlarm(Guid familyId, DateTime now)
    {
        // CancellationToken.None: a thief must not stop this by closing the connection
        await _refreshTokenStore.RevokeFamilyAsync(familyId, now, CancellationToken.None);
        throw new InvalidRefreshTokenException();
    }
}
