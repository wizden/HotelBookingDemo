using BusinessLogic.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Database
{
    public class HotelContext : DbContext
    {
        public DbSet<Hotel> Hotels { get; set; }

        public DbSet<RoomBooking> RoomBookings { get; set; }

        public DbSet<RoomType> RoomTypes { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public string? DbPath { get; }

        public HotelContext(DbContextOptions<HotelContext> options)
            : base(options)
        {
        }

        public HotelContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={DbPath}");
                Console.WriteLine($"Database path: {DbPath}.");
            }
        }
    }
}
