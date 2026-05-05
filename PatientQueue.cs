using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    class PatientQueue
    {
        private Queue<Patient> _emergency = new();
        private Queue<Patient> _regular = new();

        public void Enqueue(Patient p)
        {
            if (p is EmergencyPatient) _emergency.Enqueue(p);
            else _regular.Enqueue(p);

         
            Console.WriteLine($"{p.Name} on lisatud järjekorda");
        }

        public Patient? Dequeue()
        {
            if (_emergency.Count > 0) return _emergency.Dequeue();
            if (_regular.Count > 0) return _regular.Dequeue();
            return null;
        }

        public void ShowQueue()
        {
           
            Console.WriteLine($"Erakorralised: {_emergency.Count}, Tavalised: {_regular.Count}");
        }
    }
}
