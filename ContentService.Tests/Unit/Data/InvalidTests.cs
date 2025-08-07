using ContentService.Data;
using ContentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Tests.Unit.Data
{
    public class InvalidContentTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void AddContent_WithoutTitle_ShouldFail()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var content = new Content
            {
                Id = Guid.NewGuid(),
                Title = null!, // Invalid input
                Body = "No title",
                CreatedAt = DateTime.UtcNow
            };

            // Act & Assert
            Assert.Throws<DbUpdateException>(() =>
            {
                context.Contents.Add(content);
                context.SaveChanges();
            });
        }
    }
}
