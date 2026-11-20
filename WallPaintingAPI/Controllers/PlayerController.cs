using Microsoft.AspNetCore.Mvc;
using WallPaintingAPI.Models;

namespace WallPaintingAPI.Controllers
{
    [ApiController]
    [Route("api/player")]
    public class PlayerController : ControllerBase
    {
        [HttpGet("{id}")]
        public ActionResult<Player> GetPlayer(int id)
        {
            var player = new Player
            {
                Id = id,
                UserName = "Teszt Elek",
                Score = 1500
            };

            if (player == null)
            {
                return NotFound(); // 404-es hiba, ha nincs ilyen játékos
            }

            return Ok(player); // 200-as OK státuszkód és a JSON adat
        }
    }
}
