using Shared.Dto;
using Shared.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace BAL.Interfaces
{
    public interface IUserService
    {
        public Task<Result<UserDto>> RegisterUser(UserDto userDto);
        public Task<Result<UserDto>> LoginUser(UserDto userDto);
    }
}
