using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SmartHospital
{
    internal class EmergencyPatient : Patient
    {
        public EmergencyPatient(string name, int age, string illness, int healthLevel)
        : base(name, age, illness, healthLevel) { }

        public override void TakeMedicine()
        {
            if (HealthLevel < 30)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Adrenaliin IV kohe!");
                Console.WriteLine("  - Morfiin 4x päevas");
                Console.WriteLine("  - Antibiootikum 3x päevas");
            }
            else if (HealthLevel <= 70)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Paratsetamool 3x päevas");
                Console.WriteLine("  - Antibiootikum 2x päevas");
            }
            else
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Paratsetamool 1x päevas");
            }
        }
    }
}
