using MediatR;

namespace Watchtower.Application.Auth.Login;

public sealed record LoginUserCommand(string Email, string Password) : IRequest<LoginResult>;