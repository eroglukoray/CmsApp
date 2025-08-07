using CmsApp.UserService.Data;
using Microsoft.EntityFrameworkCore;

namespace UserService.Tests.Unit.Data
{
    public class DeleteUserTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void DeleteUser_ShouldRemove()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Koray",
                LastName = "Eroglu",
                Email = "erogluk@outlook.com",
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(user);
            context.SaveChanges();

            // Act
            context.Users.Remove(user);
            context.SaveChanges();

            // Assert
            Assert.Empty(context.Users.ToList());
        }
    }
}
