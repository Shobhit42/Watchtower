namespace Watchtower.Domain.Entities;

public class RefreshToken
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid FamilyId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? UsedAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public uint RowVersion { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(
        Guid userId, Guid familyId, string tokenHash, DateTime createdAtUtc, DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User id is required.", nameof(userId));
        if (familyId == Guid.Empty)
            throw new ArgumentException("Family id is required.", nameof(familyId));
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("Token hash is required.", nameof(tokenHash));
        EnsureUtc(createdAtUtc, nameof(createdAtUtc));
        EnsureUtc(expiresAtUtc, nameof(expiresAtUtc));
        if (expiresAtUtc <= createdAtUtc)
            throw new ArgumentException("Expiry must be after creation.", nameof(expiresAtUtc));

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            FamilyId = familyId,
            TokenHash = tokenHash,
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = expiresAtUtc
        };
    }

    public bool IsActive(DateTime nowUtc) =>
        UsedAtUtc is null && RevokedAtUtc is null && nowUtc < ExpiresAtUtc;

    public void MarkUsed(DateTime nowUtc)
    {
        EnsureUtc(nowUtc, nameof(nowUtc));
        if (!IsActive(nowUtc))
            throw new InvalidOperationException("Only an active refresh token can be used.");

        UsedAtUtc = nowUtc;
    }

    public void Revoke(DateTime nowUtc)
    {
        EnsureUtc(nowUtc, nameof(nowUtc));
        RevokedAtUtc ??= nowUtc;
    }

    private static void EnsureUtc(DateTime value, string name)
    {
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Time must be UTC.", name);
    }
}
