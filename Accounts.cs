namespace CSProject
{
    public class Accounts
    {
        public int[] HourlyFare { get; set; }
        public Dictionary<DateTime, double>[] TotalFareByDateInType { get; set; }

        public Accounts(int numberOfVehicles, int[] hourlyFare)
        {
            HourlyFare = hourlyFare;

            TotalFareByDateInType = new Dictionary<DateTime, double>[numberOfVehicles];
            for (int i = 0; i < numberOfVehicles; i++)
            {
                TotalFareByDateInType[i] = new Dictionary<DateTime, double>();
            }
        }

        public void AddPayment(int vehicleType, DateTime date, TimeSpan duration)
        {
            double hoursParked = duration.TotalHours;

            if (hoursParked < 1)
            {
                hoursParked = 1D;
            }
            else if (hoursParked - Math.Floor(hoursParked) > 0.5D)
            {
                hoursParked = Math.Ceiling(hoursParked);
            }

            double fare = hoursParked * HourlyFare[vehicleType];

            if (TotalFareByDateInType[vehicleType].ContainsKey(date))
            {
                TotalFareByDateInType[vehicleType][date] += fare;
            }
            else
            {
                TotalFareByDateInType[vehicleType][date] = fare;
            }
            // System.Console.WriteLine($"Debug: Added fare {fare} for vehicle type {vehicleType} on {date.ToString()} for duration {duration.TotalHours} hours");
        }

        public int GetTotalFareByDate(DateTime date)
        {
            int sum = 0;
            for (int i = 0; i < HourlyFare.Length; i++)
            {
                if (TotalFareByDateInType[i].ContainsKey(date))
                {
                    sum += (int)TotalFareByDateInType[i][date];
                }
            }

            // System.Console.WriteLine($"Debug: Total fare for {date.ToString()} calculated as {sum}");
            return sum;
        }

        public int GetTotalFareByDateAndType(DateTime date, int vehicleType)
        {
            if (vehicleType < 0 || vehicleType >= HourlyFare.Length)
            {
                throw new ArgumentException("Invalid vehicle type");
            }

            if (TotalFareByDateInType[vehicleType].ContainsKey(date))
            {
                return (int)TotalFareByDateInType[vehicleType][date];
            }
            return 0;
        }        

    }
}