using Watchtower.Infrastructure.Security;

namespace Watchtower.Infrastructure.Tests.Security;

public class IdentityPasswordHasherTests
{
    private readonly IdentityPasswordHasher _hasher = new();

    [Fact]
    public void Hash_DoesNotContainThePlainPassword()
    {
        var hash = _hasher.Hash("Secret123!");

        Assert.DoesNotContain("Secret123!", hash);
    }

    [Fact]
    public void Verify_WithCorrectPassword_ReturnsTrue()
    {
        var hash = _hasher.Hash("Secret123!");

        Assert.True(_hasher.Verify("Secret123!", hash));
    }

    [Theory]
    [InlineData("Secret123")]      // one character missing
    [InlineData("secret123!")]     // different case
    [InlineData("Secret123! ")]    // extra space at the end
    [InlineData("")]               // nothing typed
    public void Verify_WithWrongPassword_ReturnsFalse(string typed)
    {
        var hash = _hasher.Hash("Secret123!");

        Assert.False(_hasher.Verify(typed, hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_GivesDifferentHashes()
    {
        var first = _hasher.Hash("Secret123!");
        var second = _hasher.Hash("Secret123!");

        Assert.NotEqual(first, second);                     // salt makes them different
        Assert.True(_hasher.Verify("Secret123!", first));   // but both still work
        Assert.True(_hasher.Verify("Secret123!", second));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Hash_WithEmptyPassword_Throws(string? password)
    {
        Assert.Throws<ArgumentException>(() => _hasher.Hash(password!));
    }

    [Theory]
    [InlineData("not-base64!!")]   // not even valid text format
    [InlineData("AAAA")]           // valid format, but nonsense inside
    [InlineData("")]               // empty column
    public void Verify_WithBrokenSavedHash_ReturnsFalse(string brokenHash)
    {
        Assert.False(_hasher.Verify("Secret123!", brokenHash));
    }
}
