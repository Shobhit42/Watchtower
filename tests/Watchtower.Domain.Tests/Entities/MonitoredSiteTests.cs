using Watchtower.Domain.Entities;

namespace Watchtower.Domain.Tests.Entities
{
    public class MonitoredSiteTests
    {
        private static readonly Guid UserId = Guid.NewGuid();

        [Fact]
        public void Create_WithValidInput_IsActive()
        {
            var site = MonitoredSite.Create(UserId, "My site", "https://example.com");

            Assert.True(site.IsActive);
            Assert.Equal(UserId, site.UserId);
        }

        [Fact]
        public void Create_TrimsName()
        {
            var site = MonitoredSite.Create(UserId, "  My site  ", "https://example.com");

            Assert.Equal("My site", site.Name);
        }

        [Theory]
        [InlineData("http://example.com")]
        [InlineData("https://example.com/health?x=1")]
        public void Create_WithHttpOrHttpsUrl_Works(string url)
        {
            var site = MonitoredSite.Create(UserId, "My site", url);

            Assert.StartsWith("http", site.Url);
        }

        [Theory]
        [InlineData("ftp://example.com")]
        [InlineData("file:///C:/secret.txt")]
        [InlineData("not a url")]
        [InlineData("example.com")]
        [InlineData("")]
        public void Create_WithBadUrl_Throws(string url)
        {
            Assert.Throws<ArgumentException>(() => MonitoredSite.Create(UserId, "My site", url));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WithEmptyName_Throws(string name)
        {
            Assert.Throws<ArgumentException>(() => MonitoredSite.Create(UserId, name, "https://example.com"));
        }

        [Fact]
        public void Create_WithEmptyUserId_Throws()
        {
            Assert.Throws<ArgumentException>(() => MonitoredSite.Create(Guid.Empty, "My site", "https://example.com"));
        }

        [Fact]
        public void Pause_ThenResume_IsActiveAgain()
        {
            var site = MonitoredSite.Create(UserId, "My site", "https://example.com");

            site.Pause();
            Assert.False(site.IsActive);

            site.Resume();
            Assert.True(site.IsActive);
        }
    }
}
