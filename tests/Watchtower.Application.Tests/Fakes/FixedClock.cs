namespace Watchtower.Application.Tests.Fakes;

internal sealed class FixedClock : TimeProvider
{
    public DateTime Now { get; set; } = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    public override DateTimeOffset GetUtcNow() => Now;
}
