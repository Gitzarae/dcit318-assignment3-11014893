using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystemApp
{
    public class HealthSystemApp
    {
        private Repository<Patient> _patientRepo = new();
        private Repository<Prescription> _prescriptionRepo = new();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new();

        // Seed 2-3 patients and 4-5 prescriptions (with valid PatientIds)
        public void SeedData()
        {
            // Seed patients
            _patientRepo.Add(new Patient(1, "Ama Mensah", 29, "Female"));
            _patientRepo.Add(new Patient(2, "Kwame Asante", 45, "Male"));
            _patientRepo.Add(new Patient(3, "Abena Opoku", 62, "Female"));

            // Seed prescriptions — ensure PatientId matches seeded patients
            _prescriptionRepo.Add(new Prescription(1, 1, "Paracetamol 500mg", DateTime.Now.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Amoxicillin 250mg", DateTime.Now.AddDays(-7)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Lisinopril 10mg", DateTime.Now.AddDays(-30)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Metformin 500mg", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(5, 2, "Atorvastatin 20mg", DateTime.Now.AddDays(-5)));
        }

        // Group all prescriptions by PatientId and populate dictionary
        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();

            var all = _prescriptionRepo.GetAll();
            var groups = all.GroupBy(p => p.PatientId);

            foreach (var g in groups)
            {
                _prescriptionMap[g.Key] = g.ToList();
            }
        }

        // Prints all patients from the patient repository
        public void PrintAllPatients()
        {
            Console.WriteLine("=== Patients ===");
            foreach (var p in _patientRepo.GetAll())
            {
                Console.WriteLine(p);
            }
        }

        // Return prescriptions for a patient by id (or empty list if none)
        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list) ? new List<Prescription>(list) : new List<Prescription>();
        }

        // Print prescriptions for the selected patient id
        public void PrintPrescriptionsForPatient(int patientId)
        {
            var patient = _patientRepo.GetById(p => (p?.Id ?? -1) == patientId);
            if (patient == null)
            {
                Console.WriteLine($"No patient found with Id={patientId}");
                return;
            }

            Console.WriteLine($"\nPrescriptions for {patient.Name} (Id={patient.Id}):");
            var prescriptions = GetPrescriptionsByPatientId(patientId);
            if (!prescriptions.Any())
            {
                Console.WriteLine("  (no prescriptions found)");
                return;
            }

            foreach (var pres in prescriptions)
            {
                Console.WriteLine("  " + pres);
            }
        }
    }
}
