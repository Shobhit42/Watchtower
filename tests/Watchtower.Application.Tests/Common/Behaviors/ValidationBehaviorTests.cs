using FluentValidation;
using MediatR;
using Watchtower.Application.Common.Behaviors;

namespace Watchtower.Application.Tests.Common.Behaviors;

public class ValidationBehaviorTests
{
    // Fake request, only for these tests
    public sealed record TestRequest(string Name, int Age) : IRequest<string>;

    // Fake validators
    private sealed class NameRequiredValidator : AbstractValidator<TestRequest>
    {
        public NameRequiredValidator() => RuleFor(x => x.Name).NotEmpty();
    }

    private sealed class AgePositiveValidator : AbstractValidator<TestRequest>
    {
        public AgePositiveValidator() => RuleFor(x => x.Age).GreaterThan(0);
    }

    [Fact]
    public async Task Handle_WithNoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([]);
        var nextCalled = false;

        var result = await behavior.Handle(new TestRequest("", 0), _ =>
        {
            nextCalled = true;
            return Task.FromResult("handled");
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.Equal("handled", result);
    }

    [Fact]
    public async Task Handle_WithValidRequest_CallsNextAndReturnsResult()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([new NameRequiredValidator(), new AgePositiveValidator()]);
        var nextCalled = false;

        var result = await behavior.Handle(new TestRequest("Bob", 30), _ =>
        {
            nextCalled = true;
            return Task.FromResult("handled");
        }, CancellationToken.None);

        Assert.True(nextCalled);
        Assert.Equal("handled", result);
    }

    [Fact]
    public async Task Handle_WithInvalidRequest_ThrowsAndDoesNotCallNext()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([new NameRequiredValidator()]);
        var nextCalled = false;

        await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(new TestRequest("", 30), _ =>
            {
                nextCalled = true;
                return Task.FromResult("handled");
            }, CancellationToken.None));

        Assert.False(nextCalled);
    }

    [Fact]
    public async Task Handle_WithTwoFailingValidators_ReturnsAllErrors()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([new NameRequiredValidator(), new AgePositiveValidator()]);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            behavior.Handle(new TestRequest("", 0), _ => Task.FromResult("handled"), CancellationToken.None));

        Assert.Equal(2, ex.Errors.Count());
        Assert.Contains(ex.Errors, e => e.PropertyName == nameof(TestRequest.Name));
        Assert.Contains(ex.Errors, e => e.PropertyName == nameof(TestRequest.Age));
    }

    [Fact]
    public async Task Handle_PassesCancellationTokenToNext()
    {
        var behavior = new ValidationBehavior<TestRequest, string>([new NameRequiredValidator()]);
        using var cts = new CancellationTokenSource();
        CancellationToken received = default;

        await behavior.Handle(new TestRequest("Bob", 30), token =>
        {
            received = token;
            return Task.FromResult("handled");
        }, cts.Token);

        Assert.Equal(cts.Token, received);
    }
}
