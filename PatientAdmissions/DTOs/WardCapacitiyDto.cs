using PatientAdmissions.Enums;

namespace PatientAdmissions.DTOs
{
    /// <summary>
    /// Represents the capacity and occupancy details of a hospital ward.
    /// </summary>
    internal class WardCapacitiyDto
    {
        public WardTypes WardType {  get; set; }
        public int Beds { get; set; }
        public int Occupied { get; set; }
        public int NotOccupied { get; set; }
    }
}
