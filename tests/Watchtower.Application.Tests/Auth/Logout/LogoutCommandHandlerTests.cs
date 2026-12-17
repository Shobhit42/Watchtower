using Watchtower.Application.Auth.Logout;
using Watchtower.Application.Tests.Fakes;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Auth.Logout;

public class LogoutCommandHandlerTests
{
    private readonly FakeRefreshTokenRepository _store = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FixedClock _clock = new();
    private readonly LogoutCommandHandler _handler;

    public LogoutCommandHandlerTests()
    {
        _handler = new LogoutCommandHandler(_store, _refreshTokens, _clock);
    }

    [Fact]
    public async Task Logout_CancelsThisLoginOnly()
    {
        var laptop = LogIn("laptop-token");
        var phone = LogIn("phone-token");

        await _handler.Handle(new LogoutCommand("laptop-token"), CancellationToken.None);

        Assert.Equal(_clock.Now, laptop.RevokedAtUtc);
        Assert.True(phone.IsActive(_clock.Now));
    }

    [Fact]
    public async Task Logout_WithUnknownToken_ChangesNothing()
    {
        var phone = LogIn("phone-token");

        await _handler.Handle(new LogoutCommand("never-seen"), CancellationToken.None);

        Assert.True(phone.IsActive(_clock.Now));
    }

    private RefreshToken LogIn(string rawToken)
    {
        var token = RefreshToken.Create(
            Guid.NewGuid(), Guid.NewGuid(), _refreshTokens.Hash(rawToken), _clock.Now, _clock.Now + RefreshToken.Lifetime);
        _store.Saved.Add(token);
        return token;
    }
}
