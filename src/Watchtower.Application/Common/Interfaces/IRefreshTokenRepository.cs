using Watchtower.Domain.Entities;

namespace Watchtower.Application.Common.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token, CancellationToken cancellationToken);
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Saves the used token and its replacement together. False if another request used the token first.</summary>
    Task<bool> TryRotateAsync(RefreshToken used, RefreshToken replacement, CancellationToken cancellationToken);

    Task RevokeFamilyAsync(Guid familyId, DateTime nowUtc, CancellationToken cancellationToken);
}
