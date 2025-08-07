
using CmsApp.UserService.Data;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Tests.Unit.Data
{
    public class AppDbContextTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void AddUser_ShouldIncreaseUserCount()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Test",
                LastName = "User",
                Email = "test@example.com",
                CreatedAt = DateTime.UtcNow
            };

            // Act
            context.Users.Add(user);
            context.SaveChanges();

            // Assert
            Assert.Equal(1, context.Users.Count());
        }
    }
}