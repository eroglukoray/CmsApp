using ContentService.Data;
using ContentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Tests.Unit.Data
{
    public class UpdateContentTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void UpdateContent_ShouldModifyFields()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var content = new Content
            {
                Id = Guid.NewGuid(),
                Title = "Original Title",
                Body = "Original Body",
                CreatedAt = DateTime.UtcNow
            };

            context.Contents.Add(content);
            context.SaveChanges();

            // Act
            var existing = context.Contents.First();
            existing.Title = "Updated Title";
            existing.Body = "Updated Body";
            existing.UpdatedAt = DateTime.UtcNow;

            context.SaveChanges();

            // Assert
            var updated = context.Contents.First();
            Assert.Equal("Updated Title", updated.Title);
            Assert.Equal("Updated Body", updated.Body);
            Assert.NotNull(updated.UpdatedAt);
        }
    }
}
