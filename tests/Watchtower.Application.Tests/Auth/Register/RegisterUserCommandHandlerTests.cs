using Watchtower.Application.Auth.Register;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Auth.Register;

public class RegisterUserCommandHandlerTests
{
    private readonly FakeAppUserRepository _users = new();
    private readonly FakePasswordHasher _hasher = new();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _handler = new RegisterUserCommandHandler(_users, _hasher);
    }

    [Fact]
    public async Task Handle_NewEmail_SavesUserAndReturnsItsId()
    {
        var id = await _handler.Handle(new RegisterUserCommand("  Bob@Mail.com ", "Secret123!"), CancellationToken.None);

        var saved = Assert.Single(_users.Saved);
        Assert.Equal(saved.Id, id);
        Assert.Equal("bob@mail.com", saved.Email);
    }

    [Fact]
    public async Task Handle_StoresTheHash_NotThePlainPassword()
    {
        await _handler.Handle(new RegisterUserCommand("bob@mail.com", "Secret123!"), CancellationToken.None);

        var saved = Assert.Single(_users.Saved);
        Assert.Equal("hashed:Secret123!", saved.PasswordHash);
    }

    [Fact]
    public async Task Handle_TakenEmail_ThrowsConflictBeforeHashingAndSavesNothing()
    {
        _users.Saved.Add(AppUser.Create("bob@mail.com", "existing-hash"));

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new RegisterUserCommand("BOB@mail.com", "Secret123!"), CancellationToken.None));

        Assert.Single(_users.Saved);
        Assert.Equal(0, _hasher.HashCalls);
    }

    [Fact]
    public async Task Handle_ConflictWhileSaving_IsPassedOn()
    {
        _users.ThrowConflictOnAdd = true;   // pretend another request saved the same email a moment ago

        await Assert.ThrowsAsync<ConflictException>(() =>
            _handler.Handle(new RegisterUserCommand("bob@mail.com", "Secret123!"), CancellationToken.None));
    }

    private sealed class FakeAppUserRepository : IAppUserRepository
    {
        public List<AppUser> Saved { get; } = [];
        public bool ThrowConflictOnAdd { get; set; }

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
        {
            var normalized = AppUser.NormalizeEmail(email);
            return Task.FromResult(Saved.Any(u => u.Email == normalized));
        }

        public Task AddAsync(AppUser user, CancellationToken cancellationToken)
        {
            if (ThrowConflictOnAdd)
                throw new ConflictException("Email is already registered.");

            Saved.Add(user);
            return Task.CompletedTask;
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public int HashCalls { get; private set; }

        public string Hash(string password)
        {
            HashCalls++;
            return "hashed:" + password;
        }

        public bool Verify(string password, string passwordHash) => passwordHash == "hashed:" + password;
    }
}
