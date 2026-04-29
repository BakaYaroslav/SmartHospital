using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    internal class VIPPatient : Patient
    {
        public VIPPatient(string name, int age, string illness, int healthLevel)
        : base(name, age, illness, healthLevel) { }

        public override void TakeMedicine()
        {
            if (HealthLevel < 30)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Premium antibiootikum 3x päevas");
                Console.WriteLine("  - Šveitsi valuvaigisti 4x päevas");
                Console.WriteLine("  - Vitamiin kompleks 2x päevas");
            }
            else if (HealthLevel <= 70)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Premium paratsetamool 2x päevas");
                Console.WriteLine("  - Vitamiin kompleks 1x päevas");
            }
            else
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Vitamiin kompleks 1x päevas");
            }
        }
    }
}
