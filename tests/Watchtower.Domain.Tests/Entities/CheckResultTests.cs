using Watchtower.Domain.Entities;

namespace Watchtower.Domain.Tests.Entities
{
    public class CheckResultTests
    {
        private static readonly Guid SiteId = Guid.NewGuid();
        private static readonly DateTime CheckedAt = new(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Success_IsSuccessWithNoError()
        {
            var result = CheckResult.Success(SiteId, CheckedAt, 200, 230);

            Assert.True(result.IsSuccess);
            Assert.Null(result.ErrorMessage);
            Assert.Equal(CheckedAt, result.CheckedAtUtc);
        }

        [Fact]
        public void Failure_KeepsErrorAndIsNotSuccess()
        {
            var result = CheckResult.Failure(SiteId, CheckedAt, 5000, null, "Timeout");

            Assert.False(result.IsSuccess);
            Assert.Equal("Timeout", result.ErrorMessage);
            Assert.Null(result.StatusCode);
        }

        [Fact]
        public void Success_WithNegativeLatency_Throws()
        {
            Assert.Throws<ArgumentException>(() => CheckResult.Success(SiteId, CheckedAt, 200, -1));
        }

        [Fact]
        public void Failure_WithNegativeLatency_Throws()
        {
            Assert.Throws<ArgumentException>(() => CheckResult.Failure(SiteId, CheckedAt, -1, 500, "Server error"));
        }

        [Fact]
        public void Success_WithEmptySiteId_Throws()
        {
            Assert.Throws<ArgumentException>(() => CheckResult.Success(Guid.Empty, CheckedAt, 200, 230));
        }

        [Fact]
        public void Failure_WithEmptySiteId_Throws()
        {
            Assert.Throws<ArgumentException>(() => CheckResult.Failure(Guid.Empty, CheckedAt, 230, 500, "Server error"));
        }

        [Theory]
        [InlineData(DateTimeKind.Local)]
        [InlineData(DateTimeKind.Unspecified)]
        public void Success_WithNonUtcTime_Throws(DateTimeKind kind)
        {
            var notUtc = DateTime.SpecifyKind(CheckedAt, kind);

            Assert.Throws<ArgumentException>(() => CheckResult.Success(SiteId, notUtc, 200, 230));
        }

        [Theory]
        [InlineData(DateTimeKind.Local)]
        [InlineData(DateTimeKind.Unspecified)]
        public void Failure_WithNonUtcTime_Throws(DateTimeKind kind)
        {
            var notUtc = DateTime.SpecifyKind(CheckedAt, kind);

            Assert.Throws<ArgumentException>(() => CheckResult.Failure(SiteId, notUtc, 230, 500, "Server error"));
        }

        [Fact]
        public void EachResult_GetsItsOwnId()
        {
            var first = CheckResult.Success(SiteId, CheckedAt, 200, 230);
            var second = CheckResult.Success(SiteId, CheckedAt, 200, 230);

            Assert.NotEqual(Guid.Empty, first.Id);
            Assert.NotEqual(first.Id, second.Id);
        }
    }
}
