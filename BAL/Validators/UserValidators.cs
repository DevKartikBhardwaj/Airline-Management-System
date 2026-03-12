using Shared.Constants;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace BAL.Validators
{
    public static class UserValidators
    {
        public static (bool isValid,string errorMessage) NameValidator(string name)
        {
            if (name.Length < 3)
                return (false, "Name must be greater than 2 characters");
            return (true, "");
        }

        public static (bool isValid, string errorMessage) EmailValidator(string email)
        {
            if (!Regex.IsMatch(email, RegexPattern.email))
            {
                return (false, "Email must be example@host.domain(eg: john@gmail.com, john@step2gen.io)");
            }
            return (true, "");
        }

        public static (bool isValid, string errorMessage)PasswordValidator(string password)
        {
            if (!Regex.IsMatch(password, RegexPattern.password))
            {
                return (false, "Password must have 8 or more characters, atleast one uppercase,atleast one lowercase,atleast one digit and one special character");
            }
            return (true, "");
        }
    }
}
