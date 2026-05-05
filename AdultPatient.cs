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
            base.TakeMedicine();

            if (IsVip)
                Console.WriteLine("  (VIP: isiklik terapeut)");

            if (HealthLevel <= 50)
                Console.WriteLine("  - Täiendav vitamiinide kompleks 1x päevas");
        }
    }
}
