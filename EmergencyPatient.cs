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
            base.TakeMedicine();

            if (IsVip)
                Console.WriteLine("  (VIP: isiklik kiirabitiim)");

            Console.WriteLine("  - Erakorraline ravi koheselt!");
            Console.WriteLine("  - Hapnik ja infusioon");
            Console.WriteLine("  - Südame monitooring");
        }
    }
}
