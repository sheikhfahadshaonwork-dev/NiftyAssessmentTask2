using System.ComponentModel.Design.Serialization;

namespace CSProject
{
    public class Parking
    {
        private int _numberOfVehicles;
        private SpaceManager _spaceManager;
        public string[] VehicleSignatures { get; set; }
        private Accounts _accounts;


        public Parking(string[] vehicleSignatures, int[] capacity, int[] fare)
        {
            VehicleSignatures = vehicleSignatures;

            _numberOfVehicles = capacity.Length;

            _accounts = new Accounts(_numberOfVehicles, fare);

            _spaceManager = new SpaceManager(capacity);

        }

        private int GetVehicleType(string stringType)
        {
            int intType = -1;
            for (int i = 0; i < VehicleSignatures.Length; i++)
            {
                if (VehicleSignatures[i] == stringType)
                {
                    intType = i;
                    break;
                }
            }

            if (intType == -1)
            {
                throw new ArgumentException("Invalid vehicle type");
            }
            return intType;
        }


        private void In(string vehicleId, DateTimeOffset inTime)
        {
            _spaceManager.RequestVehicleIn(vehicleId, GetVehicleType(vehicleId.Substring(0, 2)), inTime);
        }

        private void Out(string vehicleId, DateTimeOffset outTime)
        {
            int vehicleType = GetVehicleType(vehicleId.Substring(0, 2));
            try
            {
                DateTimeOffset inTime = _spaceManager.RequestVehicleOut(vehicleId, vehicleType, outTime);
                TimeSpan duration = outTime - inTime;
                _accounts.AddPayment(vehicleType, inTime.Date, duration);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }
        }

        public void PerformAction(string action, string vehicleId, DateTimeOffset time)
        {
            if (action == "IN")
            {
                In(vehicleId, time);
            }
            else if (action == "OUT")
            {
                Out(vehicleId, time);
            }
            else
            {
                throw new ArgumentException("Invalid action. Use 'IN' or 'OUT'.");
            }

            // System.Console.WriteLine($"Debug: Performed action {action} for vehicle {vehicleId} at {time.ToString()}");
        }

        public int GetPeakHourByDate(DateTime date)
        {
            return _spaceManager.GetPeakHourByDate(date);
        }

        public int GetTotalFareByDate(DateTime date)
        {
            return _accounts.GetTotalFareByDate(date);
        }
        public int GetTotalFareByDateAndType(DateTime date, string vehicleType)
        {
            int typeInput = GetVehicleType(vehicleType);
            return _accounts.GetTotalFareByDateAndType(date, typeInput);
        }
    }
}