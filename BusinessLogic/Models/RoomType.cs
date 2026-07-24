using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.Models
{
    [Index(nameof(RoomTypeName), IsUnique = true)]
    public class RoomType
    {
        [Key]
        public short Id { get; set; }

        [Required]
        public string RoomTypeName { get; set; } = string.Empty;
    }
}
