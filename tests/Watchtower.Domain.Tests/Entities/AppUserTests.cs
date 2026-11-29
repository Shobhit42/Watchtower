using Watchtower.Domain.Entities;

namespace Watchtower.Domain.Tests.Entities
{
    public class AppUserTests
    {
        private const string Hash = "hashed-password";

        [Fact]
        public void Create_TrimsAndLowercasesEmail()
        {
            var user = AppUser.Create("  Bob@Mail.COM ", Hash);

            Assert.Equal("bob@mail.com", user.Email);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("bob.mail.com")]
        public void Create_WithInvalidEmail_Throws(string email)
        {
            Assert.Throws<ArgumentException>(() => AppUser.Create(email, Hash));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WithEmptyPasswordHash_Throws(string passwordHash)
        {
            Assert.Throws<ArgumentException>(() => AppUser.Create("bob@mail.com", passwordHash));
        }

        [Fact]
        public void Create_StoresHashUnchanged()
        {
            var user = AppUser.Create("bob@mail.com", "  Abc$123  ");

            Assert.Equal("  Abc$123  ", user.PasswordHash);
        }
    }
}
