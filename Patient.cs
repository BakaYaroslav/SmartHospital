using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    abstract class Patient
    {
        public string Name { get; set; }

        public string Illness { get; set; }

        public bool IsVip { get; set; }

        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 130)
                    throw new Exception("Vale vanus!");
                _age = value;
            }
        }

        private int _healthLevel;
        public int HealthLevel
        {
            get { return _healthLevel; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("Vale tervisetase!");
                _healthLevel = value;
            }
        }

        public Patient(string name, int age, string illness, int healthLevel)
        {
            Name = name;
            Age = age;
            Illness = illness;
            HealthLevel = healthLevel;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Nimi: {Name}, Vanus: {Age}, Haigus: {Illness}, Tervis: {HealthLevel}");
        }

        public void Diagnose()
        {
            Console.WriteLine($"{Name} diagnoos: {Illness}");
        }

        public void Treat()
        {
            Console.WriteLine($"{Name} ravi alustatud.");
            TakeMedicine();
        }

        public string GetStatus()
        {
            if (HealthLevel >= 70) return "Hea";
            if (HealthLevel >= 40) return "Rahuldav";
            return "Halb";
        }
        public void KontrolliSeisundit()
        {
            if (HealthLevel < 30)
            {
                Console.WriteLine($"{Name}: Kriitiline seisund! Vajab kohest sekkumist.");
            }
            else if (HealthLevel >= 30 && HealthLevel <= 70)
            {
                Console.WriteLine($"{Name}: Seisund on stabiilne, jätkame ravi.");
            }
            else
            {
                Console.WriteLine($"{Name}: Patsient paraneb jõudsalt.");
            }
        }
        public virtual void TakeMedicine()
        {
            if (IsVip)
              
                Console.WriteLine($"\n[VIP] {Name} saab personaalse arsti ja eelisravi");

            Disease? disease = DiseaseDatabase.Find(Illness);

            if (disease != null)
            {
               
                Console.WriteLine($"\n{Name} — diagnoos: {disease.Name}");
               
                Console.WriteLine("Ravi:");

                foreach (var med in disease.Medicines)
                {
                    if (IsVip)
                      
                        Console.WriteLine("  - " + med + " (premium kvaliteet)");
                    else
                        Console.WriteLine("  - " + med);
                }

                int boost = IsVip ? disease.HealthBoost + 10 : disease.HealthBoost;
                HealthLevel = Math.Min(100, HealthLevel + boost);

              
                Console.WriteLine($"Terviseseisund pärast ravi (healthLevel): {HealthLevel}");
            }
            else
            {
              
                Console.WriteLine($"\n{Name} — haigust '{Illness}' ei tuvastatud.");
                DiseaseDatabase.ShowAll();
            }
        }



    }
}
