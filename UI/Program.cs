using Shared.Constants;
using Shared.Enums;
using UI.Views;

namespace UI
{
    class Program
    {
       
        public static async Task Main()
        {

            Role role = Role.Admin;
            Guid id = new Guid("E66AF686-495A-4D70-8138-B540601070AD");

            UserView userView = new();
            Console.Write(Logging.welcomeMessage);
            while (true)
            {
                Console.Clear();
                Console.Write(Logging.mainMenu);
                string option = Console.ReadLine()!;
                switch (option)
                {
                    case "1":
                        await userView.RegisterUser();
                        break;
                    case "2":
                        await userView.LoginUser();
                        if (role == Role.Admin)
                        {
                            bool adminFlag = true;
                            while (adminFlag)
                            {
                                Console.Clear();
                                Console.Write(Logging.adminMenu);
                                string adminOption = Console.ReadLine();
                                switch (adminOption)
                                {
                                    case "1":
                                        
                                        break;
                                    case "7":
                                        adminFlag = false;
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                        break;
                    case "3":
                        Console.WriteLine("Exiting application...");
                        return;
                    default:
                        Console.WriteLine("Enter a valid choice");
                        break;
                }
            }
        }
    }
}
