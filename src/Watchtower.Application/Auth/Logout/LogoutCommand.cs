using MediatR;

namespace Watchtower.Application.Auth.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest;
