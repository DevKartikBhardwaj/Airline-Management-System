

namespace Shared.Constants
{
    public static class Logging
    {
        public const string welcomeMessage = "\n\n================ Welcome to AMS(Airline Management System) ================\n\n";


        public const string mainMenu = "\n\n================ Main Menu ================\n" +
                                      "1. Register\n" +
                                      "2. Login\n" +
                                      "3. Exit\n\n" +
                                      "Enter option:";

        public const string userMenu = "\n\n================ User Menu ================\n"+
                                       "1. Register\n" +
                                       "2. Login\n" +
                                       "3. Search flight\n" +
                                       "4. Book flight\n" +
                                       "5. Cancel booking\n" +
                                       "6. View booking history\n" +
                                       "7. Exit\n\n" +
                                       "Enter option:";
        public const string adminMenu = "\n\n================ Admin Menu ================\n" +
                                      "1. Add flight\n" +
                                      "2. Update flight details\n" +
                                      "3. Delete flight\n" +
                                      "4. View all flights\n" +
                                      "5. View all passenger bookings\n" +
                                      "6. Passengers by flight\n" +
                                      "7. Exit\n\n" +
                                      "Enter option:";
    }
    public static class RegexPattern
    {
        public const string password = "^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$";
        public const string email = "[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";
    }
}
