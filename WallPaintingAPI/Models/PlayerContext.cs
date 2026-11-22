using Microsoft.EntityFrameworkCore;

namespace WallPaintingAPI.Models
{
    public class PlayerContext : DbContext
    {
        public DbSet<Player> Players { get; set; }
        public DbSet<Score> Scores { get; set; }
        public PlayerContext(DbContextOptions options) : base(options)
        {

        }
    }
}
