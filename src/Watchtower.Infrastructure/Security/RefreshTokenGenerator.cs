using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Infrastructure.Security;

public sealed class RefreshTokenGenerator : IRefreshTokenGenerator
{
    public string Generate() =>
        Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    public string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
