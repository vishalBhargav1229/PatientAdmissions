using PatientAdmissions;
using PatientAdmissions.DTOs;
using PatientAdmissions.Enums;
using PatientAdmissions.Services;

Hospital hospital = new Hospital();
PatientService patientService = new PatientService();

#region Scenario 1
//Add new patient
Hospital.WardCapacitiy = [
                new() { WardType= WardTypes.Cardiology ,Beds = 15 ,NotOccupied = 11 ,Occupied = 4 },
                new() { WardType= WardTypes.Renal ,Beds = 10 ,NotOccupied = 10 ,Occupied = 0 },
                new() { WardType= WardTypes.AE ,Beds = 20 ,NotOccupied = 20 ,Occupied = 0 },
                new() { WardType= WardTypes.CriticalCare ,Beds = 8 ,NotOccupied = 8 ,Occupied = 0 }
            ];
hospital.PrintOccupancy();
//Scenario 1
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("-----------------------------------------Scenario 1----------------------------------");
Console.ResetColor();
var patient = new PatientDto();
patientService.Admit(patient);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

patientService.Discharge(patient, DischargeTypes.Home);
hospital.PrintOccupancy();
hospital.PrintPatient();
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("------------------------------------------END Secenario 1-------------------- ---------");
Console.ResetColor();
//End Scenario 1
#endregion

#region Scenario 2
Hospital.WardCapacitiy = [
                new() { WardType= WardTypes.Cardiology ,Beds = 15 ,NotOccupied = 3 ,Occupied = 12 },
                new() { WardType= WardTypes.Renal ,Beds = 10 ,NotOccupied = 4 ,Occupied = 6 },
                new() { WardType= WardTypes.AE ,Beds = 20 ,NotOccupied = 20 ,Occupied = 0 },
                new() { WardType= WardTypes.CriticalCare ,Beds = 8 ,NotOccupied = 8 ,Occupied = 0 }
            ];
hospital.PrintOccupancy();
//Scenario 2
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("-----------------------------------------Scenario 2----------------------------------");
Console.ResetColor();
var renalPatient = new PatientDto();
renalPatient.Ward = WardTypes.Renal;
patientService.Admit(renalPatient);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

patientService.Transfer(renalPatient, WardTypes.Cardiology);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

patientService.Discharge(renalPatient, DischargeTypes.Other);
hospital.PrintOccupancy();
hospital.PrintPatient();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("------------------------------------------END Secenario 2------------------------------");
Console.ResetColor();
#endregion

#region Scenario 3
//Scenario 3
Hospital.WardCapacitiy = [
                new() { WardType= WardTypes.Cardiology ,Beds = 15 ,NotOccupied = 15 ,Occupied = 0 },
                new() { WardType= WardTypes.Renal ,Beds = 10 ,NotOccupied = 10 ,Occupied = 0 },
                new() { WardType= WardTypes.AE ,Beds = 20 ,NotOccupied = 1 ,Occupied = 19 },
                new() { WardType= WardTypes.CriticalCare ,Beds = 8 ,NotOccupied = 6 ,Occupied = 2 }
            ];
hospital.PrintOccupancy();
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine("-----------------------------------------Scenario 3----------------------------------");
Console.ResetColor();
var AEPatient = new PatientDto();
AEPatient.Ward = WardTypes.AE;
patientService.Admit(AEPatient);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

patientService.Transfer(AEPatient, WardTypes.CriticalCare);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

patientService.Discharge(AEPatient, DischargeTypes.Died);
hospital.PrintOccupancy();
hospital.PrintPatient();
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine("------------------------------------------END Secenario 3------------------------------");
Console.ResetColor();
#endregion


#region Scenario 4
//Scenario 4
Hospital.WardCapacitiy = [
                new() { WardType= WardTypes.Cardiology ,Beds = 15 ,NotOccupied = 1 ,Occupied = 14 },
                new() { WardType= WardTypes.Renal ,Beds = 10 ,NotOccupied = 10 ,Occupied = 0 },
                new() { WardType= WardTypes.AE ,Beds = 20 ,NotOccupied = 20 ,Occupied = 0 },
                new() { WardType= WardTypes.CriticalCare ,Beds = 8 ,NotOccupied = 8 ,Occupied = 0 }
         ];
hospital.PrintOccupancy();
Console.ForegroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("-----------------------------------------Scenario 4----------------------------------");
Console.ResetColor();
var CardiologyPatient = new PatientDto();
patientService.Admit(CardiologyPatient);
hospital.PrintOccupancy();
hospital.PrintPatient();

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("--------------------------------------------------------------------------------------");
Console.ResetColor();

var CardiologyPatient2 = new PatientDto();
patientService.Admit(CardiologyPatient2);
hospital.PrintOccupancy();
hospital.PrintPatient();
Console.ForegroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("------------------------------------------END Secenario 4------------------------------");
Console.ResetColor();
#endregion