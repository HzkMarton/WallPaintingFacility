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

            app.MapGet("/", async context =>
            {
                string imageUrl = "https://media.discordapp.net/attachments/881977127086477386/1577004568145821807/maomao.jpg?ex=6b0efb74&is=6b0da9f4&hm=5c31c79fed41052e4afa4dd5046c217519d9488ba4d709a6fe3d37d7143b4fcb&format=webp";

                context.Response.ContentType = "text/html";

                await context.Response.WriteAsync($$"""
                        <!DOCTYPE html>
                        <html>
                        <head>
                            <meta name="viewport" content="width=device-width, initial-scale=1.0">
                            <style>
                                * {
                                    margin: 0;
                                    padding: 0;
                                    box-sizing: border-box;
                                }

                                html, body {
                                    width: 100%;
                                    height: 100%;
                                    overflow: hidden;
                                }

                                img {
                                    width: 100vw;
                                    height: 100vh;
                                    object-fit: cover;
                                    display: block;
                                }
                            </style>
                        </head>
                        <body>
                            <img src="{{imageUrl}}" alt="WallPainting API">
                        </body>
                        </html>
                """);
            });
            app.MapControllers();
            app.Run();
        }
    }
}
