using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    internal class ChildPatient : Patient
    {
        public ChildPatient(string name, int age, string illness, int healthLevel)
            : base(name, age, illness, healthLevel) { } 

       
           public override void TakeMedicine()
        {
            if (HealthLevel <= 30)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Ibuprofeen 100mg 3x päevas");
                Console.WriteLine("  - Antibiootikum 2x päevas");
                Console.WriteLine("  - Vitamiin C 1x päevas");
            }
            else if (HealthLevel <= 70)
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Paratsetamool 2x päevas");
                Console.WriteLine("  - Vitamiin C 1x päevas");
            }
            else
            {
                Console.WriteLine($"{Name} raviplaan:");
                Console.WriteLine("  - Vitamiin C 1x päevas");
            }
        }
    

    }

}
