using Microsoft.EntityFrameworkCore;
using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Infrastructure.Persistence.Repositories;

public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly WatchtowerDbContext _db;

    public RefreshTokenRepository(WatchtowerDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(RefreshToken token, CancellationToken cancellationToken)
    {
        _db.RefreshTokens.Add(token);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        _db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task<bool> TryRotateAsync(
        RefreshToken used, RefreshToken replacement, CancellationToken cancellationToken)
    {
        _db.RefreshTokens.Add(replacement);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);   // UPDATE old + INSERT new, both or nothing
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task RevokeFamilyAsync(Guid familyId, DateTime nowUtc, CancellationToken cancellationToken)
    {
        int changed;
        do
        {
            // Repeat until nothing is left: a refresh running right now could add one more token
            changed = await _db.RefreshTokens
                .Where(t => t.FamilyId == familyId && t.RevokedAtUtc == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, nowUtc), cancellationToken);
        } while (changed > 0);
    }
}
