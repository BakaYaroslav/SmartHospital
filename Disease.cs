namespace SmartHospital
{
    class Disease
    {
        public string Name { get; }
        public string[] Medicines { get; }
        public int HealthBoost { get; } // Kui palju tervis paraneb pärast ravi

        public Disease(string name, string[] medicines, int healthBoost)
        {
            Name = name;
            Medicines = medicines;
            HealthBoost = healthBoost;
        }
    }

    static class DiseaseDatabase
    {
        private static Dictionary<string, Disease> _diseases = new()
        {
            ["gripp"] = new Disease("Gripp", new[]
            {
                "Paratsetamool 500mg 3x päevas",
                "Tamiflu 75mg 2x päevas",
                "Vitamiin C 1x päevas"
            }, 25),
            ["angiin"] = new Disease("Angiin", new[]
            {
                "Antibiootikum Amoksitsilliin 3x päevas",
                "Ibuprofeen 400mg 2x päevas",
                "Kurguloputus soolveega"
            }, 20),
            ["luumurd"] = new Disease("Luumurd", new[]
            {
                "Valuvaigisti 2x päevas",
                "Kaltsium + D-vitamiin 1x päevas"
            }, 15),
            ["kopsupõletik"] = new Disease("Kopsupõletik", new[]
            {
                "Antibiootikum 3x päevas",
                "Köharohi 2x päevas",
                "Palju vedelikku"
            }, 30),
            ["diabeet"] = new Disease("Diabeet", new[]
            {
                "Insuliin vastavalt vajadusele",
                "Metformiin 2x päevas"
            }, 10),
        };

        public static Disease? Find(string input)
        {
            string key = input.Trim().ToLower();
            if (_diseases.TryGetValue(key, out Disease? disease))
                return disease;
            return null;
        }

        public static void ShowAll()
        {
           
            Console.WriteLine("Teadaolevad haigused: " + string.Join(", ", _diseases.Keys));
        }
    }
}