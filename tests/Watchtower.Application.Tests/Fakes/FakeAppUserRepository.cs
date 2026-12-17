using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Fakes;

internal sealed class FakeAppUserRepository : IAppUserRepository
{
    public List<AppUser> Saved { get; } = [];
    public bool ThrowConflictOnAdd { get; set; }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = AppUser.NormalizeEmail(email);
        return Task.FromResult(Saved.Any(u => u.Email == normalized));
    }

    public Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var normalized = AppUser.NormalizeEmail(email);
        return Task.FromResult(Saved.SingleOrDefault(u => u.Email == normalized));
    }

    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Saved.SingleOrDefault(u => u.Id == id));

    public Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        if (ThrowConflictOnAdd)
            throw new ConflictException("Email is already registered.");

        Saved.Add(user);
        return Task.CompletedTask;
    }
}
