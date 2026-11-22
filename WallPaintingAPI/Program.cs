using Microsoft.EntityFrameworkCore;
using WallPaintingAPI.Models;

namespace WallPaintingAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddDbContext<PlayerContext>(options =>
                options.UseMySQL(
                    "server=localhost;port=3306;user=root;database=wallpainting"
                ));
            var app = builder.Build();

            app.MapGet("/", () => "Hello World!");
            app.MapControllers();
            app.Run();
        }
    }
}
