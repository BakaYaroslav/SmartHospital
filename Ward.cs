using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    class Ward
    {
        public int Number { get; }
        public int MaxCapacity { get; }
        private List<Patient> _patients = new();
        public IReadOnlyList<Patient> Patients => _patients;


        public Ward(int number, int maxCapacity)
        {
            Number = number;
            MaxCapacity = maxCapacity;
        }

        public bool IsFull => Patients.Count >= MaxCapacity;

        public bool IsCorrectType(Patient p) => p switch
        {
            ChildPatient => Number == 1,
            EmergencyPatient => Number == 3,
            SurgeryPatient => Number == 4,
            _ => Number == 2,
        };

        public bool AddPatient(Patient p)
        {
            if (_patients.Count >= MaxCapacity)
            {
               
                Console.WriteLine($"Palat {Number} on täis!");
                return false;
            }

            _patients.Add(p);
          
            Console.WriteLine($"{p.Name} on paigutatud palatisse {Number}");
            return true;
        }

        public void ShowAllPatients()
        {
          
            Console.WriteLine($"\n--- Palat {Number} ({_patients.Count}/{MaxCapacity}) ---");
            foreach (var p in _patients) p.ShowInfo();
        }
    }
}
