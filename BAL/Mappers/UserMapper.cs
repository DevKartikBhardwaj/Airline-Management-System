using DAL.Entities;
using Shared.Dto;

namespace BAL.Mappers
{
    public static class UserMapper
    {
        extension(UserDto userDto)
        {
            public User ToEntity()
            {
                return new User { 
                    Name=userDto.Name,
                    Email=userDto.Email,
                    Password=userDto.Password,
                    Role=userDto.Role
                };
            }
        }
    }
}
