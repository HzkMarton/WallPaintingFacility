using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WallPaintingAPI.Models
{
    [Table("users")]
    public class Player
    {
        public string Name { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Password { get; set; }
        [Column("pfp_url")]
        public string? ProfilePicture_URL { get; set; }

    }
}
