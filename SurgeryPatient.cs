using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    internal class SurgeryPatient : Patient
    {
        public SurgeryPatient(string name, int age, string illness, int healthLevel)
        : base(name, age, illness, healthLevel) { }

        public override void TakeMedicine()
        {
            if (HealthLevel < 30)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Üldanesteesia");
                Console.WriteLine("  - Morfiin 4x päevas");
                Console.WriteLine("  - Antibiootikum 3x päevas");
            }
            else if (HealthLevel <= 70)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Kohalik anesteesia");
                Console.WriteLine("  - Ibuprofeen 2x päevas");
            }
            else
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Valuvaigisti 1x päevas");
            }
        }
    }
}
