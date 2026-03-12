using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Dto
{
    public class UserDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public  string? Password { get; set; }
        public Role Role { get; set; } = Role.User;
        public List<BookingDto> Bookings { get; set; }
    }
}
