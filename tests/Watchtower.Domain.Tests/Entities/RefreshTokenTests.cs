using Watchtower.Domain.Entities;

namespace Watchtower.Domain.Tests.Entities;

public class RefreshTokenTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Expires = Now.AddDays(7);

    private static RefreshToken NewToken() =>
        RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "some-hash", Now, Expires);

    [Fact]
    public void NewToken_IsActive()
    {
        Assert.True(NewToken().IsActive(Now));
    }

    [Fact]
    public void Token_IsActiveUntilJustBeforeExpiry()
    {
        var token = NewToken();

        Assert.True(token.IsActive(Expires.AddSeconds(-1)));
        Assert.False(token.IsActive(Expires));
    }

    [Fact]
    public void MarkUsed_MakesTokenInactive()
    {
        var token = NewToken();

        token.MarkUsed(Now.AddMinutes(15));

        Assert.Equal(Now.AddMinutes(15), token.UsedAtUtc);
        Assert.False(token.IsActive(Now.AddMinutes(15)));
    }

    [Fact]
    public void MarkUsed_Twice_Throws()
    {
        var token = NewToken();
        token.MarkUsed(Now);

        Assert.Throws<InvalidOperationException>(() => token.MarkUsed(Now.AddMinutes(1)));
    }

    [Fact]
    public void MarkUsed_AfterRevoke_Throws()
    {
        var token = NewToken();
        token.Revoke(Now);

        Assert.Throws<InvalidOperationException>(() => token.MarkUsed(Now.AddMinutes(1)));
    }

    [Fact]
    public void MarkUsed_AfterExpiry_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => NewToken().MarkUsed(Expires));
    }

    [Fact]
    public void Revoke_Twice_KeepsTheFirstTime()
    {
        var token = NewToken();

        token.Revoke(Now);
        token.Revoke(Now.AddHours(1));

        Assert.Equal(Now, token.RevokedAtUtc);
        Assert.False(token.IsActive(Now));
    }

    [Fact]
    public void Create_ExpiryNotAfterCreation_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "some-hash", Now, Now));
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Create_NonUtcTime_Throws(DateTimeKind kind)
    {
        var notUtc = DateTime.SpecifyKind(Now, kind);

        Assert.Throws<ArgumentException>(() =>
            RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "some-hash", notUtc, Expires));
    }
}
