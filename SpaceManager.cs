namespace CSProject
{
    public class SpaceManager
    {
        public int[] ParkingCapacity { get; set; }
        private Dictionary<(DateTime, int), int> HourlyVehicleIn { get; set; }
        private Dictionary<(DateTime, int), int> HourlyVehicleOut { get; set; }
        private Dictionary<string, DateTimeOffset> VehiclesInside { get; set; }
        public SpaceManager(int[] capacity)
        {
            ParkingCapacity = capacity;

            HourlyVehicleIn = new Dictionary<(DateTime, int), int>();
            HourlyVehicleOut = new Dictionary<(DateTime, int), int>();

            VehiclesInside = new Dictionary<string, DateTimeOffset>();
        }

        private void RecordVehicleIn(string vehicleId, int vehicleType, DateTimeOffset inTime)
        {
            VehiclesInside[vehicleId] = inTime;

            ParkingCapacity[vehicleType]--;

            var key = (inTime.Date, inTime.Hour);
            if (HourlyVehicleIn.ContainsKey(key))
            {
                HourlyVehicleIn[key]++;
            }
            else
            {
                HourlyVehicleIn[key] = 1;
            }
        }

        private void RecordVehicleOut(int vehicleType, DateTimeOffset outTime)
        {
            ParkingCapacity[vehicleType]++;
            var key = (outTime.Date, outTime.Hour);
            if (HourlyVehicleOut.ContainsKey(key))
            {
                HourlyVehicleOut[key]++;
            }
            else
            {
                HourlyVehicleOut[key] = 1;
            }
        }

        public void RequestVehicleIn(string vehicleId, int vehicleType, DateTimeOffset inTime)
        {
            if (VehiclesInside.ContainsKey(vehicleId))
            {
                Console.WriteLine($"Vehicle {vehicleId} is already inside. Ignoring IN request..........");
                return;
            }

            //if the parking is full for the vehicle type, ignore the request
            if (ParkingCapacity[vehicleType] <= 0)
            {
                Console.WriteLine($"Parking is full for vehicle type {vehicleType}. Ignoring IN request..........");
                return;
            }

            RecordVehicleIn(vehicleId, vehicleType, inTime);

            Console.WriteLine($"Vehicle {vehicleId} of type {vehicleType} entered at {inTime}. Remaining capacity: {ParkingCapacity[vehicleType]}");
        }

        public DateTimeOffset RequestVehicleOut(string vehicleId, int vehicleType, DateTimeOffset outTime)
        {
            if (!VehiclesInside.ContainsKey(vehicleId))
            {
                throw new Exception($"Vehicle {vehicleId} is not inside. Ignoring OUT request..........");
            }
            RecordVehicleOut(vehicleType, outTime);

            var ret = VehiclesInside[vehicleId];
            VehiclesInside.Remove(vehicleId);

            Console.WriteLine($"Vehicle {vehicleId} of type {vehicleType} exited at {outTime}. Remaining capacity: {ParkingCapacity[vehicleType]}");

            return ret;
        }

        public int GetPeakHourByDate(DateTime date)
        {
            int inside = 0;
            int peakHour = -1;

            for (int hour = 0; hour < 24; hour++)
            {
                var key = (date, hour);
                int gotIn = HourlyVehicleIn.GetValueOrDefault(key, 0);
                int gotOut = HourlyVehicleOut.GetValueOrDefault(key, 0);

                int insideinThisHour = gotIn - gotOut;

                if (inside < insideinThisHour)
                {
                    inside = insideinThisHour;
                    peakHour = hour;
                }
            }
            if (peakHour == -1)
            {
                throw new Exception("No vehicles parked on this date.");
            }
            return peakHour;
        }


    }
}