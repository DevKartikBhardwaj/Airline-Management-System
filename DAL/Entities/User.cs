using Shared.Enums;

namespace DAL.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public Role Role { get; set; }

        public List<Booking> Bookings { get; set; } = [];
    }
}
