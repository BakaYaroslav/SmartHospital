using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    internal class AdultPatient : Patient
    {

        public AdultPatient(string name, int age, string illness, int healthLevel)
        : base(name, age, illness, healthLevel) { }

        public override void TakeMedicine()
        {
            if (HealthLevel < 30)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Morfiin 3x päevas");
                Console.WriteLine("  - Antibiootikum 2x päevas");
                Console.WriteLine("  - Paratsetamool 3x päevas");
            }
            else if (HealthLevel <= 70)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Paratsetamool 2x päevas");
                Console.WriteLine("  - Ibuprofeen 1x päevas");
            }
            else
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Vitamiin D 1x päevas");
            }
        }
    }
}
