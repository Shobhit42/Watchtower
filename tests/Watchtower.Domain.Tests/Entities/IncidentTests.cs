using System;
using System.Collections.Generic;
using System.Text;
using Watchtower.Domain.Entities;

namespace Watchtower.Domain.Tests.Entities
{
    public class IncidentTests
    {
        private static readonly Guid SiteId = Guid.NewGuid();
        private static readonly DateTime Start = new(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Open_IsValidInput_IsOpen()
        {
            // Act
            var incident = Incident.Open(SiteId, Start, "Timeout");

            //Assert
            Assert.True(incident.IsOpen);
            Assert.Equal(SiteId, incident.MonitoredSiteId);
            Assert.Equal(Start, incident.StartedAtUtc);
        }

        [Fact]
        public void Open_WithEmptySiteId_Throws()
        {
            Assert.Throws<ArgumentException>(() => Incident.Open(Guid.Empty, Start, "Timeout"));
        }

        [Fact]
        public void Resolve_Twice_SecondCallReturnsFalseAndKeepsFirstTime()
        {
            // Arrange
            var incident = Incident.Open(SiteId, Start, "Timeout");
            var firstFix = Start.AddMinutes(5);
            var secondFix = Start.AddMinutes(9);
            incident.Resolve(firstFix);

            // Act
            var result = incident.Resolve(secondFix);

            // Assert
            Assert.False(result);
            Assert.Equal(firstFix, incident.ResolvedAtUtc);
        }

        [Fact]
        public void Resolve_BeforeStart_Throws()
        {
            var incident = Incident.Open(SiteId, Start, "Timeout");

            Assert.Throws<ArgumentException>(() => incident.Resolve(Start.AddMinutes(-1)));
            Assert.True(incident.IsOpen);
        }

        [Fact]
        public void Duration_WhenResolved_IsTimeBetweenStartAndResolve()
        {
            var incident = Incident.Open(SiteId, Start, "Timeout");

            incident.Resolve(Start.AddMinutes(7));

            Assert.Equal(TimeSpan.FromMinutes(7), incident.Duration);
        }

        [Theory]
        [InlineData(DateTimeKind.Local)]
        [InlineData(DateTimeKind.Unspecified)]
        public void Open_WithNonUtcTime_Throws(DateTimeKind kind)
        {
            var notUtc = DateTime.SpecifyKind(Start, kind);

            Assert.Throws<ArgumentException>(() => Incident.Open(SiteId, notUtc, "Timeout"));
        }

        [Theory]
        [InlineData(DateTimeKind.Local)]
        [InlineData(DateTimeKind.Unspecified)]
        public void Resolve_WithNonUtcTime_ThrowsAndStaysOpen(DateTimeKind kind)
        {
            var incident = Incident.Open(SiteId, Start, "Timeout");
            var notUtc = DateTime.SpecifyKind(Start.AddMinutes(5), kind);

            Assert.Throws<ArgumentException>(() => incident.Resolve(notUtc));
            Assert.True(incident.IsOpen);
        }

        [Fact]
        public void Duration_WhenOpen_IsNull()
        {
            var incident = Incident.Open(SiteId, Start, "Timeout");

            Assert.Null(incident.Duration);
        }
    }
}
