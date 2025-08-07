using CmsApp.UserService.Data;
using Microsoft.EntityFrameworkCore;

namespace UserService.Tests.Unit.Data
{
    public class UpdateUserTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void UpdateUser_ShouldChangeEmail()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Koray",
                LastName = "Eroglu",
                Email = "erogluk@eskimail.com",
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(user);
            context.SaveChanges();

            // Act
            var existing = context.Users.First();
            existing.Email = "erogluk@newmail.com";
            context.SaveChanges();

            // Assert
            var updated = context.Users.First();
            Assert.Equal("erogluk@newmail.com", updated.Email);
        }
    }

}
