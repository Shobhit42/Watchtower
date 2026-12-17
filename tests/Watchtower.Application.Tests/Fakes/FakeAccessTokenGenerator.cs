using Watchtower.Application.Common.Interfaces;
using Watchtower.Domain.Entities;

namespace Watchtower.Application.Tests.Fakes;

internal sealed class FakeAccessTokenGenerator : IAccessTokenGenerator
{
    public static readonly DateTime Expires = new(2026, 1, 1, 12, 15, 0, DateTimeKind.Utc);
    public int Calls { get; private set; }

    public AccessToken Generate(AppUser user)
    {
        Calls++;
        return new AccessToken("token-for:" + user.Id, Expires);
    }
}
