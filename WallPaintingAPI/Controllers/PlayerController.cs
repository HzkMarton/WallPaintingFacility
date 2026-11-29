using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WallPaintingAPI.Models;

namespace WallPaintingAPI.Controllers
{
    [ApiController]
    [Route("api/player")]
    public class PlayerController : ControllerBase
    {
        private readonly PlayerContext _context;
        public PlayerController(PlayerContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> CreatePlayer([FromBody] Player player)
        {
            if (string.IsNullOrWhiteSpace(player.Name) ||
                string.IsNullOrWhiteSpace(player.Password))
            {
                return BadRequest("Name and password are required.");
            }

            bool nameExists = await _context.Players
                .AnyAsync(p => p.Name == player.Name);

            if (nameExists)
            {
                return Conflict("This player name is already taken.");
            }

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return Created($"api/player/{player.Id}", new
            {
                player.Id,
                player.Name,
                player.ProfilePicture_URL
            });
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPlayer(string name)
        {
            var player = await _context.Players
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name == name);

            if (player == null)
            {
                return NotFound("Player not found.");
            }

            return Ok(new
            {
                player.Id,
                player.Name,
                player.Password,
                player.ProfilePicture_URL
            });
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Player player)
        {
            var existingPlayer = await _context.Players
                .FirstOrDefaultAsync(p => p.Name == player.Name);

            if (existingPlayer == null)
            {
                return NotFound("Felhasználó nem létezik.");
            }

            if (existingPlayer.Password != player.Password)
            {
                return Unauthorized("Helytelen jelszó.");
            }

            return Ok(existingPlayer);
        }
        [HttpGet]
        public async Task<IActionResult> GetPlayers()
        {
            var players = await _context.Players
                .AsNoTracking()
                .ToListAsync();

            return Ok(players);
        }
    }
}
namespace WallPaintingAPI.Controllers
{
    [ApiController]
    [Route("api/score")]
    public class ScoreController : ControllerBase
    {
        private readonly PlayerContext _context;

        public ScoreController(PlayerContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetScores()
        {
            var scores = await _context.Scores.AsNoTracking().Join(
                _context.Players.AsNoTracking(),
                score => score.Player_Id,
                player => player.Id,
                (score, player) => new
                {
                    score.Id,
                    PlayerName = player.Name,
                    score.Level,
                    score.Steps,
                    score.Time
                }
            ).ToListAsync();

            return Ok(scores);
        }
    }
}