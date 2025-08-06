using ContentService.Models;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Content> Contents => Set<Content>();
    }
}
