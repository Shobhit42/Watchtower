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
    private readonly LoginUserCommandHandler _handler;
    private readonly AppUser _bob = AppUser.Create("bob@mail.com", "hashed:Secret123!");

    public LoginUserCommandHandlerTests()
    {
        _users.Saved.Add(_bob);
        _handler = new LoginUserCommandHandler(_users, _hasher, _tokens);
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
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsAndStillDoesTheSlowHash()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _handler.Handle(new LoginUserCommand("nobody@mail.com", "Secret123!"), CancellationToken.None));

        Assert.Equal(1, _hasher.HashCalls);
        Assert.Equal(0, _tokens.Calls);
    }

    private sealed class FakeAccessTokenGenerator : IAccessTokenGenerator
    {
        public static readonly DateTime Expires = new(2026, 1, 1, 12, 15, 0, DateTimeKind.Utc);
        public int Calls { get; private set; }

        public AccessToken Generate(AppUser user)
        {
            Calls++;
            return new AccessToken("token-for:" + user.Id, Expires);
        }
    }
}
