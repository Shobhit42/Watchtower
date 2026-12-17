using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Fakes;

internal sealed class FakeRefreshTokenRepository : IRefreshTokenRepository
{
    public List<RefreshToken> Saved { get; } = [];
    public bool AnotherRequestWins { get; set; }

    public Task AddAsync(RefreshToken token, CancellationToken cancellationToken)
    {
        Saved.Add(token);
        return Task.CompletedTask;
    }

    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        Task.FromResult(Saved.SingleOrDefault(t => t.TokenHash == tokenHash));

    public Task<bool> TryRotateAsync(
        RefreshToken used, RefreshToken replacement, CancellationToken cancellationToken)
    {
        if (AnotherRequestWins)
            return Task.FromResult(false);

        Saved.Add(replacement);
        return Task.FromResult(true);
    }

    public Task RevokeFamilyAsync(Guid familyId, DateTime nowUtc, CancellationToken cancellationToken)
    {
        foreach (var token in Saved.Where(t => t.FamilyId == familyId))
            token.Revoke(nowUtc);

        return Task.CompletedTask;
    }
}
