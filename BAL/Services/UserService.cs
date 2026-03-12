
using BAL.Interfaces;
using BAL.Mappers;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Repositories;
using Shared.Dto;
using Shared.Results;

namespace BAL.Services
{
    public class UserService:IUserService
    {

        private readonly IUserRepository _userRepository;
        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public async Task<Result<UserDto>> RegisterUser(UserDto userDto)
        {
            Result<UserDto> result = new();
            try
            {
                await _userRepository.AddAsync(userDto.ToEntity());
                await _userRepository.SaveAsync();
            }
            catch (Exception)
            {
                result.HasError = true;
                result.ErrorMessage = "Error! User registraion failed";
            }
            return result;
        }

        public async Task<Result<UserDto>> LoginUser(UserDto userDto)
        {
            Result<UserDto> result = new();
            try
            {
                List<User> users = await _userRepository.FetchAll();
                User? user = users.FirstOrDefault(user => user.Email.ToLower() == userDto.Email?.ToLower());
                if (user is null)
                    throw new Exception("Error! User not exist");

                if (user.Password != userDto.Password)
                    throw new Exception("Error! Password doesn't match");

            }
            catch (Exception e)
            {
                result.HasError = true;
                result.ErrorMessage = e.Message;
            }
            return result;
        }
    }
}
