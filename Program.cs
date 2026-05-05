namespace SmartHospital
{
    enum PatientType
    {
        Child = 1,
        Adult = 2,
        Emergency = 3,
        Surgery = 4,
    }

    class Program
    {
      
        static PatientType DetermineType(int age, int healthLevel)
        {
            if (age < 18) return PatientType.Child;
            if (healthLevel <= 20) return PatientType.Emergency;
            if (healthLevel <= 50) return PatientType.Surgery;
            return PatientType.Adult;
        }

        static void Main()
        {
            List<Patient> patients = new List<Patient>();

            int count = 0;
            while (true)
            {
                Console.Write("Mitu patsienti lisada? ");
                if (int.TryParse(Console.ReadLine(), out count) && count > 0)
                    break;
                Console.WriteLine("Palun sisesta korrektne arv!");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\n--- Patsient {i + 1} ---");

                Console.Write("Nimi: ");
                string name = Console.ReadLine() ?? "";

                int age = 0;
                while (true)
                {
                    Console.Write("Vanus: ");
                    if (int.TryParse(Console.ReadLine(), out age) && age >= 0 && age <= 130)
                        break;
                    Console.WriteLine("Vale vanus! Sisesta 0-130.");
                }

                Console.Write("Haigus: ");
                string illness = Console.ReadLine() ?? "";

                int healthLevel = 0;
                while (true)
                {
                    Console.Write("Tervisetase (0-100): ");
                    if (int.TryParse(Console.ReadLine(), out healthLevel) && healthLevel >= 0 && healthLevel <= 100)
                        break;
                    Console.WriteLine("Vale tervisetase! Sisesta 0-100.");
                }

           
                PatientType type = DetermineType(age, healthLevel);

                Patient patient = type switch
                {
                    PatientType.Child => new ChildPatient(name, age, illness, healthLevel),
                    PatientType.Adult => new AdultPatient(name, age, illness, healthLevel),
                    PatientType.Emergency => new EmergencyPatient(name, age, illness, healthLevel),
                    PatientType.Surgery => new SurgeryPatient(name, age, illness, healthLevel),
                    _ => new AdultPatient(name, age, illness, healthLevel),
                };

                Console.Write("See on VIP patsient? (jah/ei): ");
                patient.IsVip = Console.ReadLine()?.Trim().ToLower() == "jah";

                patients.Add(patient);
                Console.WriteLine($"Lisatud: {type}" + (patient.IsVip ? " [VIP]" : ""));
            }

            Console.WriteLine("\n========== KÕIK PATSIENDID ==========\n");

            var hospital = new Hospital("SmartHospital");
            var ward1 = new Ward(1, 3);  // lapsed
            var ward2 = new Ward(2, 5);  // täiskasvanud
            var ward3 = new Ward(3, 2);  // erakorralised
            var ward4 = new Ward(4, 3);  // operatsioon
            hospital.AddWard(ward1);
            hospital.AddWard(ward2);
            hospital.AddWard(ward3);
            hospital.AddWard(ward4);

            var queue = new PatientQueue();
            foreach (var p in patients) queue.Enqueue(p);

            static bool TryAddToWard(List<Ward> wards, Patient patient)
            {
                Ward? suitable = wards.FirstOrDefault(w =>
                    w.IsCorrectType(patient) && !w.IsFull);

                suitable ??= wards.FirstOrDefault(w => !w.IsFull);

                if (suitable != null)
                {
                    suitable.AddPatient(patient);
                    return true;
                }

                Console.WriteLine($"{patient.Name}: vabad palatid puuduvad!");
                return false;
            }

            Patient? next;
            while ((next = queue.Dequeue()) != null)
            {
                next.ShowInfo();
                next.TakeMedicine();

                if (next.HealthLevel >= 80)
                {
                    Console.WriteLine($"{next.Name}: tervis on hea, palatit ei vajata. Väljakirjutamine!");
                    continue;
                }

                TryAddToWard(hospital.Wards, next);
            }

            hospital.GetStats();
            hospital.ShowAll();
        }
    }
}