using CmsApp.UserService.Data;
using Microsoft.EntityFrameworkCore;

namespace UserService.Tests.Unit.Data
{
    public class InvalidUserTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void AddUser_WithoutEmail_ShouldFail()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "No",
                LastName = "Email",
                Email = null!, // Email boş!
                CreatedAt = DateTime.UtcNow
            };

            // Act & Assert
            Assert.Throws<DbUpdateException>(() =>
            {
                context.Users.Add(user);
                context.SaveChanges();
            });
        }
    }
}
