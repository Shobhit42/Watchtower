using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Watchtower.Domain.Entities;
using Watchtower.Infrastructure.Security;

namespace Watchtower.Infrastructure.Tests.Security;

public class JwtAccessTokenGeneratorTests
{
    private const string Key = "unit-test-key-that-is-long-enough-123456";
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly AppUser _user = AppUser.Create("bob@mail.com", "some-hash");
    private readonly JwtAccessTokenGenerator _generator;

    public JwtAccessTokenGeneratorTests()
    {
        var options = Options.Create(new JwtOptions
        {
            Issuer = "test-issuer",
            Audience = "test-audience",
            SigningKey = Key,
            AccessTokenMinutes = 15
        });

        _generator = new JwtAccessTokenGenerator(options, new FixedClock());
    }

    [Fact]
    public void Generate_PutsUserIdAndEmailInTheToken()
    {
        var jwt = new JsonWebToken(_generator.Generate(_user).Value);

        Assert.Equal(_user.Id.ToString(), jwt.Subject);
        Assert.Equal("bob@mail.com", jwt.GetClaim("email").Value);
    }

    [Fact]
    public void Generate_ExpiresAfter15Minutes()
    {
        var token = _generator.Generate(_user);
        var jwt = new JsonWebToken(token.Value);

        Assert.Equal(Now.AddMinutes(15), token.ExpiresAtUtc);
        Assert.Equal(Now.AddMinutes(15), jwt.ValidTo);
    }

    [Fact]
    public void Generate_Twice_GivesDifferentTokenIds()
    {
        var first = new JsonWebToken(_generator.Generate(_user).Value);
        var second = new JsonWebToken(_generator.Generate(_user).Value);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Token_WithOurKey_IsValid()
    {
        var token = _generator.Generate(_user).Value;

        Assert.True(await IsValid(token, Key));
    }

    [Fact]
    public async Task Token_CheckedWithAnotherKey_IsNotValid()
    {
        var token = _generator.Generate(_user).Value;

        Assert.False(await IsValid(token, "another-key-that-is-also-long-enough-999"));
    }

    [Fact]
    public async Task Token_WithChangedUserId_IsNotValid()
    {
        var parts = _generator.Generate(_user).Value.Split('.');   // header, payload, signature

        var payload = Base64UrlEncoder.Decode(parts[1]);
        var changed = payload.Replace(_user.Id.ToString(), Guid.NewGuid().ToString());
        var fakeToken = $"{parts[0]}.{Base64UrlEncoder.Encode(changed)}.{parts[2]}";

        Assert.False(await IsValid(fakeToken, Key));
    }

    private static async Task<bool> IsValid(string token, string key)
    {
        var rules = new TokenValidationParameters
        {
            ValidIssuer = "test-issuer",
            ValidAudience = "test-audience",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            ValidateLifetime = false   // our fixed clock is in the past; expiry has its own test
        };

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, rules);
        return result.IsValid;
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
