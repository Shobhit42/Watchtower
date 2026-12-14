using FluentValidation.TestHelper;
using Watchtower.Application.Auth.Register;

namespace Watchtower.Application.Tests.Auth.Register;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(new RegisterUserCommand("bob@mail.com", "Secret123!"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public void BadEmail_HasEmailError(string email)
    {
        var result = _validator.TestValidate(new RegisterUserCommand(email, "Secret123!"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void EmailLongerThan320_HasEmailError()
    {
        var email = new string('a', 312) + "@mail.com";   // 321 characters

        var result = _validator.TestValidate(new RegisterUserCommand(email, "Secret123!"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Short12")]          // 7 characters
    public void TooShortPassword_HasPasswordError(string password)
    {
        var result = _validator.TestValidate(new RegisterUserCommand("bob@mail.com", password));

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void PasswordLongerThan128_HasPasswordError()
    {
        var result = _validator.TestValidate(new RegisterUserCommand("bob@mail.com", new string('a', 129)));

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(128)]
    public void PasswordAtTheLimits_IsValid(int length)
    {
        var result = _validator.TestValidate(new RegisterUserCommand("bob@mail.com", new string('a', length)));

        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }
}
