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
            base.TakeMedicine();

            if (IsVip)
                Console.WriteLine("  (VIP: kliiniku parim kirurg)");

            Console.WriteLine("  - Operatsioonieelne ettevalmistus");
            Console.WriteLine("  - Üldanesteesia");
            Console.WriteLine("  - Operatsioonijärgne jälgimine");
        }
    }
}
