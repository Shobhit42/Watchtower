using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Infrastructure.Security;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private const int IterationCount = 210_000;

    private readonly PasswordHasher<object> _inner = new(
        Options.Create(new PasswordHasherOptions { IterationCount = IterationCount }));

    public string Hash(string password)
    {
        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password is required.", nameof(password));

        // Microsoft's hasher asks for a user object but never uses it.
        return _inner.HashPassword(null!, password);
    }

    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(passwordHash))
            return false;

        try
        {
            var result = _inner.VerifyHashedPassword(null!, passwordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            // A broken saved hash means "login failed", not "app crashed".
            return false;
        }
    }
}