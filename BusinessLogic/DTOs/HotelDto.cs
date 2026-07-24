namespace BusinessLogic.DTOs
{
    public class HotelDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Description { get; set; }
    }
}
