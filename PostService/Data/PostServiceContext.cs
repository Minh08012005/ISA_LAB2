using Microsoft.EntityFrameworkCore;
using PostService.Entities;

namespace PostService.Data
{
    public class PostServiceContext : DbContext
    {
        public PostServiceContext(DbContextOptions<PostServiceContext> options) : base(options) { }
        public DbSet<User> User { get; set; } = null!;
        public DbSet<Post> Post { get; set; } = null!;
    }
}
