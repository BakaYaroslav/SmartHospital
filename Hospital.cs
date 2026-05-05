using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    class Hospital
    {
        private List<Ward> _wards = new();
        public string Name { get; }
        public List<Ward> Wards => _wards;

        public Hospital(string name) { Name = name; }
        public void AddWard(Ward w) => _wards.Add(w);
        public void GetStats()
        {
            int total = _wards.Sum(w => w.Patients.Count);
            Console.WriteLine($"\n=== {Name}: {total} patsientid {_wards.Count} paalatis ===");
        }
        public void ShowAll() => _wards.ForEach(w => w.ShowAllPatients());
    }
}
