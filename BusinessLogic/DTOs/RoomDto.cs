namespace BusinessLogic.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public short MaxOccupancy { get; set; }

        public string RoomType { get; set; } = string.Empty;

        public string Hotel { get; set; } = string.Empty;
    }
}
