using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required]
        public short MaxOccupancy { get; set; }

        public RoomType? RoomType { get; set; }

        public Hotel? Hotel { get; set; }
    }
}
