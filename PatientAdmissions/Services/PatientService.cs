using PatientAdmissions.DTOs;
using PatientAdmissions.Enums;

namespace PatientAdmissions.Services
{
    internal class PatientService
    {
        public readonly WardService wardService = new();

        /// <summary>
        /// Admits a patient to their assigned ward if capacity allows.
        /// </summary>
        /// <param name="patient">The patient to be admitted.</param>
        public void Admit(PatientDto patient)
        {
            if (patient.IsAdmitted)
            {
                Console.WriteLine("Patient already admitted.");
                return;
            }

            if (wardService.IsWardBedExist(patient.Ward))
            {
                //Add provide to patients
                this.wardService.ProvideWard(patient.Ward);

                patient?.IsAdmitted = true;
                Hospital.Patients.Add(patient!);

            }
        }

        /// <summary>
        /// Transfers a patient from their current ward to another ward,
        /// ensuring capacity constraints are respected.
        /// </summary>
        /// <param name="patient">The patient to transfer.</param>
        /// <param name="changeWard">The target ward to transfer the patient to.</param>
        public void Transfer(PatientDto patient, WardTypes changeWard)
        {

            if (!patient.IsAdmitted)
            {
                Console.WriteLine("Patient is not admitted.");
                return;
            }

            if (wardService.IsWardBedExist(changeWard))
            {
                //Change ward of patients
                this.wardService.ChangeWard(patient.Ward, changeWard);

                var existPatient = Hospital.Patients.FirstOrDefault(x => x.Id == patient.Id);

                if (existPatient != null)
                {
                    existPatient?.Ward = changeWard;
                }

            }
        }

        /// <summary>
        /// Discharges a patient from their current ward and updates their status
        /// based on the discharge destination.
        /// </summary>
        /// <param name="patient">The patient to discharge.</param>
        /// <param name="dischargeType">The discharge destination (Home, Died, Other).</param>
        public void Discharge(PatientDto patient, DischargeTypes dischargeType)
        {
            if (!patient.IsAdmitted)
            {
                Console.WriteLine("Patient is not admitted.");
                return;
            }

            this.wardService.RemoveWard(patient.Ward);

            var existPatient = Hospital.Patients.FirstOrDefault(x => x.Id == patient.Id);

            if (existPatient != null)
            {
                existPatient?.IsAdmitted = false;
                existPatient?.IsDischarged = true;
                patient.Discharge = dischargeType;
                if (dischargeType == DischargeTypes.Died)
                {
                    existPatient?.IsDeceased = true;
                    patient.DateOfDeath = DateTime.Now;
                }
            }
        }
    }
}
