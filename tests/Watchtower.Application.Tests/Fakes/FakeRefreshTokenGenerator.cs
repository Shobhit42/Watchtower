using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Application.Tests.Fakes;

internal sealed class FakeRefreshTokenGenerator : IRefreshTokenGenerator
{
    private int _count;

    public string Generate() => "refresh-" + ++_count;

    public string Hash(string token) => "hash-of:" + token;
}
