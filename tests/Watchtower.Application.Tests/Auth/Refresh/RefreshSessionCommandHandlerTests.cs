using Watchtower.Application.Auth.Login;
using Watchtower.Application.Auth.Refresh;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Tests.Fakes;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Auth.Refresh;

public class RefreshSessionCommandHandlerTests
{
    private readonly FakeAppUserRepository _users = new();
    private readonly FakeRefreshTokenRepository _store = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FakeAccessTokenGenerator _tokens = new();
    private readonly FixedClock _clock = new();
    private readonly RefreshSessionCommandHandler _handler;
    private readonly AppUser _bob = AppUser.Create("bob@mail.com", "some-hash");

    public RefreshSessionCommandHandlerTests()
    {
        _users.Saved.Add(_bob);
        _handler = new RefreshSessionCommandHandler(_store, _refreshTokens, _users, _tokens, _clock);
    }

    [Fact]
    public async Task ActiveToken_IsSwappedForANewOneInTheSameFamily()
    {
        var old = LogIn("R1");

        var result = await Refresh("R1");

        Assert.Equal("token-for:" + _bob.Id, result.AccessToken);
        Assert.NotEqual("R1", result.RefreshToken);
        Assert.NotNull(old.UsedAtUtc);

        var replacement = Assert.Single(_store.Saved, t => t != old);
        Assert.Equal(old.FamilyId, replacement.FamilyId);
        Assert.Equal("hash-of:" + result.RefreshToken, replacement.TokenHash);
        Assert.True(replacement.IsActive(_clock.Now));
    }

    [Fact]
    public async Task UsedToken_ComesBack_CancelsThatFamilyOnly()
    {
        var laptop = LogIn("laptop-token");
        var phone = LogIn("phone-token");
        await Refresh("laptop-token");

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => Refresh("laptop-token"));

        Assert.All(_store.Saved.Where(t => t.FamilyId == laptop.FamilyId), t => Assert.NotNull(t.RevokedAtUtc));
        Assert.True(phone.IsActive(_clock.Now));
    }

    [Fact]
    public async Task TwoRequestsAtOnce_TheLoserSoundsTheAlarm()
    {
        var token = LogIn("R1");
        _store.AnotherRequestWins = true;

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => Refresh("R1"));

        Assert.NotNull(token.RevokedAtUtc);
        Assert.Equal(0, _tokens.Calls);
    }

    [Fact]
    public async Task ExpiredToken_IsRefusedWithoutAlarm()
    {
        var token = LogIn("R1");
        _clock.Now = _clock.Now.AddDays(7);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => Refresh("R1"));

        Assert.Null(token.RevokedAtUtc);
        Assert.Equal(0, _tokens.Calls);
    }

    [Fact]
    public async Task RevokedToken_IsRefused()
    {
        LogIn("R1").Revoke(_clock.Now);

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => Refresh("R1"));

        Assert.Equal(0, _tokens.Calls);
    }

    [Fact]
    public async Task UnknownToken_IsRefused()
    {
        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() => Refresh("never-seen"));

        Assert.Equal(0, _tokens.Calls);
    }

    private RefreshToken LogIn(string rawToken)
    {
        var token = RefreshToken.Create(
            _bob.Id, Guid.NewGuid(), _refreshTokens.Hash(rawToken), _clock.Now, _clock.Now + RefreshToken.Lifetime);
        _store.Saved.Add(token);
        return token;
    }

    private Task<LoginResult> Refresh(string rawToken) =>
        _handler.Handle(new RefreshSessionCommand(rawToken), CancellationToken.None);
}
