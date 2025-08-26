using System;
using System.IO;


namespace CSProject
{
    public class Program
    {
        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("seed.txt");

            string[] vehicleSignatures = new string[3];
            int[] capacity = new int[3];
            int[] fare = new int[3];

            for (int i = 0; i < 3; i++)
            {
                var readLine = sr.ReadLine();
                if (readLine == null)
                {
                    throw new InvalidOperationException("Unexpected end of file.");
                }
                var line = readLine.Split(' ');
                vehicleSignatures[i] = line[0];

                capacity[i] = int.Parse(line[1]);
                fare[i] = int.Parse(line[2]);
            }

            //now create parking object
            Parking parking = new Parking(vehicleSignatures, capacity, fare);

            while (!sr.EndOfStream)
            {
                string? readLine = sr.ReadLine();
                var line = readLine.Split(' ');

                string action = line[0];
                string vehicleId = line[1];
                DateTimeOffset time = DateTimeOffset.Parse(line[2]);

                try
                {
                    parking.PerformAction(action, vehicleId, time);
                }catch(Exception ex)
                {
                    Console.WriteLine($"Error processing action {action} for vehicle {vehicleId} at {time}: {ex.Message}");
                }
            }


            while (true)
            {
                Menu.Display();
                Console.Write("Enter your choice: ");
                int choice;
                int.TryParse(Console.ReadLine(), out choice);

                if (choice < 1 || choice > 5)
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }


                if (choice == 5)
                {
                    break;
                }

                if (choice == 1)
                {
                    Console.Write("Enter the command (IN/OUT VehicleID YYYY-MM-DDTHH:MM:SS+00:00): ");
                    var input = Console.ReadLine();
                    if (input == null)
                    {
                        Console.WriteLine("Invalid input. Please try again.");
                        continue;
                    }
                    var parts = input.Split(' ');

                    try
                    {
                        parking.PerformAction(parts[0], parts[1], DateTimeOffset.Parse(parts[2]));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }

                else if (choice == 2)
                {
                    Console.Write("Enter the date (YYYY-MM-DD): ");

                    string? input = Console.ReadLine();
                    DateTime date;
                    if (!DateTime.TryParse(input, out date))
                    {
                        Console.WriteLine("Invalid date format. Please try again.");
                        continue;
                    }
                    int totalFare = parking.GetTotalFareByDate(date);
                    Console.WriteLine($"Total fare for {date.ToShortDateString()}: {totalFare}");
                }
                else if (choice == 3)
                {
                    Console.Write("Enter the date (YYYY-MM-DD): ");
                    string? dateInput = Console.ReadLine();
                    DateTime date;
                    if (!DateTime.TryParse(dateInput, out date))
                    {
                        Console.WriteLine("Invalid date format. Please try again.");
                        continue;
                    }

                    Console.Write("Enter the vehicle type: ");
                    string? typeInput = Console.ReadLine();
                    try
                    {
                        int totalFareByType = parking.GetTotalFareByDateAndType(date, typeInput);
                        Console.WriteLine($"Total fare for {typeInput} on {date.ToShortDateString()}: {totalFareByType}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
                else if (choice == 4)
                {
                    Console.Write("Enter the date (YYYY-MM-DD): ");
                    string? input = Console.ReadLine();

                    DateTime date;
                    if (!DateTime.TryParse(input, out date))
                    {
                        Console.WriteLine("Invalid date format. Please try again.");
                        continue;
                    }
                    try
                    {
                        int peakHour = parking.GetPeakHourByDate(date);
                        Console.WriteLine($"Peak hour for {date.ToShortDateString()}: {peakHour}:00");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
                Console.Read();
            }

        }
    }
}