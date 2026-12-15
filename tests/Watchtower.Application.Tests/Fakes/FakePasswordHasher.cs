using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Application.Tests.Fakes;

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public int HashCalls { get; private set; }

    public string Hash(string password)
    {
        HashCalls++;
        return "hashed:" + password;
    }

    public bool Verify(string password, string passwordHash) => passwordHash == "hashed:" + password;
}
