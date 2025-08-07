using ContentService.Data;
using ContentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Tests.Unit.Data
{
    public class AppDbContextTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void AddContent_ShouldIncreaseContentCount()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var content = new Content
            {
                Id = Guid.NewGuid(),
                Title = "Test Title",
                Body = "Test Body",
                CreatedAt = DateTime.UtcNow
            };

            // Act
            context.Contents.Add(content);
            context.SaveChanges();

            // Assert
            Assert.Equal(1, context.Contents.Count());
        }
    }
}