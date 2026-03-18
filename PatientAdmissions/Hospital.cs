using PatientAdmissions.DTOs;
using PatientAdmissions.Enums;

namespace PatientAdmissions
{
    internal class Hospital
    {
        public static List<WardCapacitiyDto> WardCapacitiy = [
                new() { WardType= WardTypes.Cardiology ,Beds = 15 ,NotOccupied = 15 ,Occupied = 0 },
                new() { WardType= WardTypes.Renal ,Beds = 10 ,NotOccupied = 10 ,Occupied = 0 },
                new() { WardType= WardTypes.AE ,Beds = 20 ,NotOccupied = 20 ,Occupied = 0 },
                new() { WardType= WardTypes.CriticalCare ,Beds = 8 ,NotOccupied = 8 ,Occupied = 0 }
            ];

        public static List<PatientDto> Patients { get; set; } = [];

        /// <summary>
        /// Prints the current bed occupancy status of all wards in the hospital.
        /// </summary>
        public void PrintOccupancy()
        {
            Console.WriteLine("--------------Print Ward Occupancy---------------------");
            foreach (var item in WardCapacitiy)
            {
                Console.WriteLine($"{item.WardType.ToString()}: (Occupied Beds: {item.Occupied}, Capacity: {item.Beds}" +
                    $", Not Occupied: {item.NotOccupied})");
            }
            Console.WriteLine("-------------------------------------------------------");
        }

        /// <summary>
        /// Prints detailed information about all patients in the system.
        /// </summary>
        public void PrintPatient()
        {
            Console.WriteLine("-------------- Patient Details ---------------------");

            foreach (var item in Patients)
            {
                Console.WriteLine(
                    $"Id: {item.Id} | " +
                    $"Admitted: {item.IsAdmitted} | " +
                    $"Discharged: {item.IsDischarged} | " +
                    $"Ward: {item.Ward} | " +
                    $"Discharge Type: {item.Discharge} | " +
                    $"Deceased: {item.IsDeceased} | " +
                    $"Date Of Death: {(item.DateOfDeath.HasValue ? item.DateOfDeath.Value.ToString("u") : "N/A")}"
                );
            }

            Console.WriteLine("---------------------------------------------------");
        }
    }
}

