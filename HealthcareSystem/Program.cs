using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthcareSystem
{
    public class Repository<T> {
        private List<T> items = new List<T>();
        public void Add(T item) => items.Add(item);
        public List<T> GetAll() => items;
        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
        public bool Remove(Func<T, bool> predicate) {
            var item = GetById(predicate);
            if (item != null) return items.Remove(item);
            return false;
        }
    }

    public class Patient {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; 
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty; 
        public Patient(int id, string name, int age, string gender) { Id = id; Name = name; Age = age; Gender = gender; }
    }

    public class Prescription {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string MedicationName { get; set; } = string.Empty; 
        public DateTime DateIssued { get; set; }
        public Prescription(int id, int patientId, string med, DateTime date) { Id = id; PatientId = patientId; MedicationName = med; DateIssued = date; }
    }

    public class HealthSystemApp {
        private Repository<Patient> _patientRepo = new Repository<Patient>();
        private Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

        public void SeedData() {
            _patientRepo.Add(new Patient(1, "Kwame Mensah", 30, "Male"));
            _patientRepo.Add(new Patient(2, "Ama Serwaa", 25, "Female"));
            _patientRepo.Add(new Patient(3, "Kofi Agyemang", 45, "Male"));
            
            _prescriptionRepo.Add(new Prescription(101, 1, "Paracetamol", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(102, 1, "Amoxicillin", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(103, 2, "Artemether", DateTime.Now));
            _prescriptionRepo.Add(new Prescription(104, 3, "Ibuprofen", DateTime.Now));
        }

        public void BuildPrescriptionMap() {
            foreach (var rx in _prescriptionRepo.GetAll()) {
                if (!_prescriptionMap.ContainsKey(rx.PatientId)) _prescriptionMap[rx.PatientId] = new List<Prescription>();
                _prescriptionMap[rx.PatientId].Add(rx);
            }
        }

        public void PrintAllPatients() {
            Console.WriteLine("--- All Patients ---");
            foreach (var p in _patientRepo.GetAll()) Console.WriteLine($"ID: {p.Id}, Name: {p.Name}");
        }

        public void PrintPrescriptionsForPatient(int patientId) {
            Console.WriteLine($"\n--- Prescriptions for Patient ID {patientId} ---");
            if (_prescriptionMap.TryGetValue(patientId, out var prescriptions)) {
                foreach (var rx in prescriptions) Console.WriteLine($"- {rx.MedicationName} (Issued: {rx.DateIssued:d})");
            } else { Console.WriteLine("No prescriptions found."); }
        }
    }

    class Program {
        static void Main() {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();
            app.PrintPrescriptionsForPatient(1);
        }
    }
}