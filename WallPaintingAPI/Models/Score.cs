using System.ComponentModel.DataAnnotations.Schema;

namespace WallPaintingAPI.Models
{
    [Table("achievements")]
    public class Score
    {
        public int Id { get; set; }
        public int Time {  get; set; }
        public int Level { get; set; }
        public int Steps { get; set; }
        public int Player_Id { get; set; }
    }
}
