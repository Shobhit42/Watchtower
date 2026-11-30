using MediatR;

namespace Watchtower.Application.Auth.Register;

public sealed record RegisterUserCommand(string Email, string Password) : IRequest<Guid>;