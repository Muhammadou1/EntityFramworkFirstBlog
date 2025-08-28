using Microsoft.EntityFrameworkCore;


namespace MyFirstBlog
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);
            builder.Services.AddHostedService<Worker>();

            builder.Services.AddDbContext<BloggingContext>(options => options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TweeterDatabase"), ServiceLifetime.Singleton);

            var host = builder.Build();
            host.Run();
        }
    }

}