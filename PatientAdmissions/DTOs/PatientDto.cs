using PatientAdmissions.Enums;

namespace PatientAdmissions.DTOs
{
    /// <summary>
    /// Represents a patient within the hospital system,
    /// including their admission, discharge, and status details.
    /// </summary>
    internal class PatientDto
    {
        public Guid Id { get; } = Guid.NewGuid();
        public bool IsAdmitted { get; set; } = false;
        public bool IsDeceased { get; set; } = false;
        public DateTime? DateOfDeath { get; set; } = null!;
        public DischargeTypes? Discharge { get; set; } = null!;
        public bool IsDischarged { get; set; } = false;
        public WardTypes Ward { get; set; } = WardTypes.Cardiology;
    }
}
