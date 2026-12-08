using Blog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Blog.Api.Persistence
{
    public class BlogDbContext(
        DbContextOptions<BlogDbContext> dbContextOptions)
        : DbContext(dbContextOptions)
    {
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<Comment> Comments => Set<Comment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(BlogDbContext).Assembly);
        }
    }
}