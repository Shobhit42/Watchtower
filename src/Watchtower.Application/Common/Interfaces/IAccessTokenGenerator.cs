using Watchtower.Domain.Entities;

namespace Watchtower.Application.Common.Interfaces;

public interface IAccessTokenGenerator
{
    AccessToken Generate(AppUser user);
}

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);