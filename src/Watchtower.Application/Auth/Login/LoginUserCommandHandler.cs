using MediatR;
using Watchtower.Application.Common.Exceptions;
using Watchtower.Application.Common.Interfaces;

namespace Watchtower.Application.Auth.Login;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResult>
{
    private readonly IAppUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenGenerator _tokens;

    public LoginUserCommandHandler(
        IAppUserRepository users, IPasswordHasher passwordHasher, IAccessTokenGenerator tokens)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokens = tokens;
    }

    public async Task<LoginResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null)
        {
            _passwordHasher.Hash(request.Password);   // same slow work as Verify, so timing gives nothing away
            throw new InvalidCredentialsException();
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new InvalidCredentialsException();

        var token = _tokens.Generate(user);
        return new LoginResult(token.Value, token.ExpiresAtUtc);
    }
}
