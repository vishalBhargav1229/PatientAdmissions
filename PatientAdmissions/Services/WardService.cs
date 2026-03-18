using PatientAdmissions.Enums;

namespace PatientAdmissions.Services
{
    internal class WardService
    {
        /// <summary>
        /// Checks if there is at least one available bed in the specified ward.
        /// </summary>
        /// <param name="wardType">The ward type to check.</param>
        /// <returns>True if the ward has at least one free bed; otherwise, false.</returns>
        public bool IsWardBedExist(WardTypes wardType)
        {
            bool isExist = true;
            var notOccupied = Hospital.WardCapacitiy.FirstOrDefault(e => e.WardType == wardType)!.NotOccupied;
            if (notOccupied == 0)
            {
                Console.WriteLine($"Ward {wardType.ToString()} is full. Cannot admit patient.");
                isExist = false;
            }
            return isExist;
        }

        /// <summary>
        /// Retrieves the ward object for the specified ward type.
        /// </summary>
        /// <param name="wardType">The type of ward to retrieve.</param>
        /// <returns>The corresponding WardCapacitiyDto object.</returns>
        public void ProvideWard(WardTypes wardType)
        {
            var ward = Hospital.WardCapacitiy.FirstOrDefault(x => x.WardType == wardType);

            if (ward != null)
            {
                ward.Occupied += 1;
                ward.NotOccupied -= 1;
            }
        }

        /// <summary>
        /// Changes the ward assignment of all patients from one ward to another.
        /// </summary>
        /// <param name="oldWardType">The current ward type from which patients will be moved.</param>
        /// <param name="newWardType">The target ward type to which patients will be reassigned.</param>
        public void ChangeWard(WardTypes oldWardType, WardTypes newWardType)
        {
            this.RemoveWard(oldWardType);
            this.ProvideWard(newWardType);
        }

        /// <summary>
        /// Removes a ward from the hospital's ward list.
        /// </summary>
        /// <param name="wardType">The type of ward to remove.</param>
        public void RemoveWard(WardTypes wardType)
        {
            var ward = Hospital.WardCapacitiy.FirstOrDefault(x => x.WardType == wardType);

            if (ward != null)
            {
                ward.Occupied -= 1;
                ward.NotOccupied += 1;
            }
        }
    }
}
