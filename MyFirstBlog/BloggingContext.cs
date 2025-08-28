using Microsoft.EntityFrameworkCore;


namespace MyFirstBlog
{
    public class BloggingContext : DbContext
    {
        public DbSet<Twitter> Tweets { get; set; }
        public DbSet<Comment> TwitterComments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
        }
        public BloggingContext(DbContextOptions<BloggingContext> options)
            : base(options)
        {
        }

    }

}