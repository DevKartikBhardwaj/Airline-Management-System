using BAL.Interfaces;
using BAL.Services;
using BAL.Validators;
using Shared.Dto;
using Shared.Enums;

namespace UI.Views
{
    public class UserView
    {
        private readonly IUserService _userService;
        public UserView()
        {
            _userService = new UserService();
        }

        public async Task RegisterUser()
        {
            Console.WriteLine("--------- Register User --------");
            
            UserDto userDto = new();
            while (!UserValidators.NameValidator(userDto.Name??"").isValid)
            {
                Console.Write("Name: ");
                userDto.Name=Console.ReadLine();

                var nameValidity=UserValidators.NameValidator(userDto.Name ?? "");
                if(!nameValidity.isValid)
                    Console.WriteLine(nameValidity.errorMessage);
            }

            while (!UserValidators.EmailValidator(userDto.Email ?? "").isValid)
            {
                Console.Write("Email: ");
                userDto.Email = Console.ReadLine();

                var emailValidity = UserValidators.EmailValidator(userDto.Email ?? "");
                if (!emailValidity.isValid)
                    Console.WriteLine(emailValidity.errorMessage);
            }

            while (!UserValidators.PasswordValidator(userDto.Password ?? "").isValid)
            {
                Console.Write("Password: ");
                userDto.Password = Console.ReadLine();

                var passwordValidity = UserValidators.PasswordValidator(userDto.Password ?? "");
                if (!passwordValidity.isValid)
                    Console.WriteLine(passwordValidity.errorMessage);
            }
            Role role;
            Console.Write("Role: ");
            while(!Enum.TryParse<Role>(Console.ReadLine(),out role))
            {
                Console.WriteLine("Enter a valid role");
                Console.Write("Role: ");
            }
            
            userDto.Role = role;

            Console.WriteLine("Pending! User registration initiated");

            var result=await _userService.RegisterUser(userDto);
            if (result.HasError)
            {
                Console.WriteLine(result.ErrorMessage);
            }else Console.WriteLine("Suceess! User registration completed");
        }

        public async Task LoginUser()
        {
            Console.WriteLine("--------- Login User --------");
           
            UserDto userDto = new();

            Console.Write("Email: ");
            userDto.Email = Console.ReadLine();

            Console.Write("Password: ");
            userDto.Password = Console.ReadLine();

            Console.WriteLine("Pending! User login initiated");

            var result = await _userService.LoginUser(userDto);
            if (result.HasError)
            {
                Console.WriteLine(result.ErrorMessage);
                return;
            }
            
            Console.WriteLine("Suceess! User login completed");
            
        }
    }
}
