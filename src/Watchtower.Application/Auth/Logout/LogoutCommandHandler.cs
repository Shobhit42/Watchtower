using MediatR;
using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Application.Auth.Logout;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepository _refreshTokenStore;
    private readonly IRefreshTokenGenerator _refreshTokens;
    private readonly TimeProvider _clock;

    public LogoutCommandHandler(
        IRefreshTokenRepository refreshTokenStore, IRefreshTokenGenerator refreshTokens, TimeProvider clock)
    {
        _refreshTokenStore = refreshTokenStore;
        _refreshTokens = refreshTokens;
        _clock = clock;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await _refreshTokenStore.GetByHashAsync(
            _refreshTokens.Hash(request.RefreshToken), cancellationToken);

        if (token is null)
            return;   // nothing to cancel, so the user is already logged out

        await _refreshTokenStore.RevokeFamilyAsync(
            token.FamilyId, _clock.GetUtcNow().UtcDateTime, cancellationToken);
    }
}
