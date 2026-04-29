namespace SmartHospital
{
    enum PatientType
    {
        Child = 1,
        Adult = 2,
        Emergency = 3,
        Surgery = 4,
        VIP = 5
    }
    class Program
    {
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
                string name = Console.ReadLine();

             
                int age = 0;
                while (true)
                {
                    Console.Write("Vanus: ");
                    if (int.TryParse(Console.ReadLine(), out age) && age >= 0 && age <= 130)
                        break;
                    Console.WriteLine("Vale vanus! Sisesta 0-130.");
                }

                Console.Write("Haigus: ");
                string illness = Console.ReadLine();

               
                int healthLevel = 0;
                while (true)
                {
                    Console.Write("Tervisetase (0-100): ");
                    if (int.TryParse(Console.ReadLine(), out healthLevel) && healthLevel >= 0 && healthLevel <= 100)
                        break;
                    Console.WriteLine("Vale tervisetase! Sisesta 0-100.");
                }

                int typeNumber = 0;
                while (true)
                {
                    Console.WriteLine("Tüüp: 1=Laps  2=Täiskasvanu  3=Erakorraline  4=Operatsioon  5=VIP");
                    Console.Write("Vali tüüp: ");
                    if (int.TryParse(Console.ReadLine(), out typeNumber) && typeNumber >= 1 && typeNumber <= 5)
                        break;
                    Console.WriteLine("Vale tüüp! Sisesta 1-5.");
                }

                PatientType type = (PatientType)typeNumber;

                Patient patient = null;

                switch (type)
                {
                    case PatientType.Child: patient = new ChildPatient(name, age, illness, healthLevel); break;
                    case PatientType.Adult: patient = new AdultPatient(name, age, illness, healthLevel); break;
                    case PatientType.Emergency: patient = new EmergencyPatient(name, age, illness, healthLevel); break;
                    case PatientType.Surgery: patient = new SurgeryPatient(name, age, illness, healthLevel); break;
                    case PatientType.VIP: patient = new VIPPatient(name, age, illness, healthLevel); break;
                }

                patients.Add(patient);
                Console.WriteLine($"Lisatud: {type}");
            }

            Console.WriteLine("\n========== KÕIK PATSIENDID ==========\n");

            foreach (var patient in patients)
            {
                patient.ShowInfo();
                patient.TakeMedicine();
                patient.KontrolliSeisundit();
                Console.WriteLine("Seisund: " + patient.GetStatus());
                Console.WriteLine();
            }
        }
    }
    }
