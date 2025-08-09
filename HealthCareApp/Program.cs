using System;

namespace HealthSystemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();

            // choose a patient id to print prescriptions for (1,2 or 3 from seed)
            Console.WriteLine("\nChoose a PatientId to display prescriptions (enter number), or press Enter to use 2:");
            var input = Console.ReadLine();
            int idToShow = 2;
            if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input, out var parsed))
            {
                idToShow = parsed;
            }

            app.PrintPrescriptionsForPatient(idToShow);
        }
    }
}
