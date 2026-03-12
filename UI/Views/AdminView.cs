
using Shared.Dto;

namespace UI.Views
{
    public static class AdminView
    {
        public static void AddFlight()
        {
            FlightDto flightDto = new();

            Console.Write("Flight number: ");
            int flightNumber;
            while (!int.TryParse(Console.ReadLine(),out flightNumber))
            {
                Console.WriteLine("Error! Enter a valid flight number");
                Console.Write("Flight number: ");
            }

            flightDto.FlightNumber = flightNumber;

            Console.Write("Source: ");
            flightDto.Source = Console.ReadLine();

            Console.Write("Destination: ");
            flightDto.Destination= Console.ReadLine();

            Console.Write("Departure time: ");
            DateTime departureTime;
            while (!DateTime.TryParse(Console.ReadLine(), out departureTime))
            {
                Console.WriteLine("Error! Enter a valid departure time");
                Console.Write("Departure time: ");
            }

            flightDto.DepartureTime = departureTime;


            Console.Write("Arrival time: ");
            DateTime arrivalTime;
            while (!DateTime.TryParse(Console.ReadLine(), out arrivalTime))
            {
                Console.WriteLine("Error! Enter a valid arrival time");
                Console.Write("Arrival time: ");
            }

            flightDto.ArrivalTime = arrivalTime;

           
            Console.Write("Price: ");
            

    }
    }
}
