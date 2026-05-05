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
            base.TakeMedicine();

            if (IsVip)
                Console.WriteLine("  (VIP: eraldi tuba ja mängunurk)");

            if (HealthLevel <= 70)
                Console.WriteLine("  - Vitamiin C 1x päevas");
        }


    }

}
