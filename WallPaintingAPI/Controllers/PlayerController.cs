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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlayer(int id)
        {
            var player = await _context.Players
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (player == null)
            {
                return NotFound(); // 404-es hiba, ha nincs ilyen játékos
            }
            return Ok(new
            {
                player.Id,
                player.Name,
                player.Password,
                player.ProfilePicture_URL
            }); // 200-as OK státuszkód és a JSON adat
        }
    }
}
