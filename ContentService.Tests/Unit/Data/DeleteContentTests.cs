using ContentService.Data;
using ContentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Tests.Unit.Data
{

    public class DeleteContentTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public void DeleteContent_ShouldRemoveSuccessfully()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var content = new Content
            {
                Id = Guid.NewGuid(),
                Title = "Delete Content",
                Body = "Temporary",
                CreatedAt = DateTime.UtcNow
            };

            context.Contents.Add(content);
            context.SaveChanges();

            // Act
            context.Contents.Remove(content);
            context.SaveChanges();

            // Assert
            Assert.Empty(context.Contents.ToList());
        }
    }
}
