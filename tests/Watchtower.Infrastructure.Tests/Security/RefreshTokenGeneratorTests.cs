using Watchtower.Infrastructure.Security;

namespace Watchtower.Infrastructure.Tests.Security;

public class RefreshTokenGeneratorTests
{
    private readonly RefreshTokenGenerator _generator = new();

    [Fact]
    public void Generate_Twice_GivesDifferentTokens()
    {
        Assert.NotEqual(_generator.Generate(), _generator.Generate());
    }

    [Fact]
    public void Generate_Is32BytesOfRandomText()
    {
        Assert.Equal(43, _generator.Generate().Length);   // 32 bytes written as Base64Url
    }

    [Fact]
    public void Hash_SameToken_GivesSameHash()
    {
        var token = _generator.Generate();

        Assert.Equal(_generator.Hash(token), _generator.Hash(token));
    }

    [Fact]
    public void Hash_IsSha256InHex()
    {
        // the well-known SHA-256 result for "abc"
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", _generator.Hash("abc"));
    }
}
