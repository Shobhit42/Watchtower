using Watchtower.Application.Auth.Login;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Application.Tests.Fakes;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Auth.Login;

public class LoginUserCommandHandlerTests
{
    private readonly FakeAppUserRepository _users = new();
    private readonly FakePasswordHasher _hasher = new();
    private readonly FakeAccessTokenGenerator _tokens = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FakeRefreshTokenRepository _refreshTokenStore = new();
    private readonly FixedClock _clock = new();
    private readonly LoginUserCommandHandler _handler;
    private readonly AppUser _bob = AppUser.Create("bob@mail.com", "hashed:Secret123!");

    public LoginUserCommandHandlerTests()
    {
        _users.Saved.Add(_bob);
        _handler = new LoginUserCommandHandler(
            _users, _hasher, _tokens, _refreshTokens, _refreshTokenStore, _clock);
    }

    [Fact]
    public async Task Handle_RightPassword_ReturnsTokenForThatUser()
    {
        var result = await _handler.Handle(new LoginUserCommand(" BOB@mail.com ", "Secret123!"), CancellationToken.None);

        Assert.Equal("token-for:" + _bob.Id, result.AccessToken);
        Assert.Equal(FakeAccessTokenGenerator.Expires, result.ExpiresAtUtc);
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsAndMakesNoToken()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _handler.Handle(new LoginUserCommand("bob@mail.com", "wrong"), CancellationToken.None));

        Assert.Equal(0, _tokens.Calls);
        Assert.Empty(_refreshTokenStore.Saved);
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsAndStillDoesTheSlowHash()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _handler.Handle(new LoginUserCommand("nobody@mail.com", "Secret123!"), CancellationToken.None));

        Assert.Equal(1, _hasher.HashCalls);
        Assert.Equal(0, _tokens.Calls);
        Assert.Empty(_refreshTokenStore.Saved);
    }

    [Fact]
    public async Task Handle_RightPassword_SavesOnlyTheHashOfTheRefreshToken()
    {
        var result = await _handler.Handle(new LoginUserCommand("bob@mail.com", "Secret123!"), CancellationToken.None);

        var saved = Assert.Single(_refreshTokenStore.Saved);
        Assert.Equal("refresh-1", result.RefreshToken);
        Assert.Equal("hash-of:refresh-1", saved.TokenHash);
        Assert.Equal(_bob.Id, saved.UserId);
        Assert.Equal(_clock.Now.AddDays(7), saved.ExpiresAtUtc);
    }

    [Fact]
    public async Task Handle_TwoLogins_StartTwoFamilies()
    {
        var command = new LoginUserCommand("bob@mail.com", "Secret123!");

        await _handler.Handle(command, CancellationToken.None);
        await _handler.Handle(command, CancellationToken.None);

        Assert.Equal(2, _refreshTokenStore.Saved.Count);
        Assert.NotEqual(_refreshTokenStore.Saved[0].FamilyId, _refreshTokenStore.Saved[1].FamilyId);
    }
}
