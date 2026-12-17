using MediatR;
using Watchtower.Application.Auth.Login;

namespace Watchtower.Application.Auth.Refresh;

public sealed record RefreshSessionCommand(string RefreshToken) : IRequest<LoginResult>;
