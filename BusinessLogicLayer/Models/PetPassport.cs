using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Models
{
    public class VaccinationRecord
    {
        public int Id { get; set; }
        public VaccineType VaccineType { get; set; }
        public DateTime Date { get; set; }
        public DateTime NextDueDate { get; set; }
        public string VaccineName { get; set; }
        public string BatchNumber { get; set; }
        public int VeterinarianId { get; set; }

        public VaccinationRecord() { }

        public VaccinationRecord(VaccineType type, string vaccineName, DateTime nextDue, int vetId)
        {
            VaccineType = type;
            VaccineName = vaccineName;
            Date = DateTime.Now;
            NextDueDate = nextDue;
            VeterinarianId = vetId;
        }

        public bool IsOverdue()
        {
            return DateTime.Now > NextDueDate;
        }
    }

    public class AntiParasiticTreatment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string PreparationName { get; set; }
        public DateTime NextDueDate { get; set; }
        public int VeterinarianId { get; set; }

        public AntiParasiticTreatment() { }

        public AntiParasiticTreatment(string preparationName, DateTime nextDue, int vetId)
        {
            PreparationName = preparationName;
            Date = DateTime.Now;
            NextDueDate = nextDue;
            VeterinarianId = vetId;
        }
    }

    public class ChronicDisease
    {
        public int Id { get; set; }
        public ChronicDiseaseType Type { get; set; }
        public DateTime DiagnosisDate { get; set; }
        public string Description { get; set; }
        public string Restrictions { get; set; }

        public ChronicDisease() { }

        public ChronicDisease(ChronicDiseaseType type, string description, string restrictions)
        {
            Type = type;
            Description = description;
            Restrictions = restrictions;
            DiagnosisDate = DateTime.Now;
        }
    }
    public class PetPassport
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string PassportNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public List<VaccinationRecord> Vaccinations { get; set; }
        public List<AntiParasiticTreatment> AntiParasiticTreatments { get; set; }
        public List<ChronicDisease> ChronicDiseases { get; set; }
        public string Allergies { get; set; }
        public List<string> PastSurgeries { get; set; }
        public string SpecialNotes { get; set; }

        public PetPassport()
        {
            Vaccinations = new List<VaccinationRecord>();
            AntiParasiticTreatments = new List<AntiParasiticTreatment>();
            ChronicDiseases = new List<ChronicDisease>();
            PastSurgeries = new List<string>();
            IssueDate = DateTime.Now;
        }

        public PetPassport(int petId, string passportNumber)
        {
            PetId = petId;
            PassportNumber = passportNumber;
            IssueDate = DateTime.Now;
            Vaccinations = new List<VaccinationRecord>();
            AntiParasiticTreatments = new List<AntiParasiticTreatment>();
            ChronicDiseases = new List<ChronicDisease>();
            PastSurgeries = new List<string>();
        }

        public void AddVaccination(VaccinationRecord vaccination)
        {
            Vaccinations.Add(vaccination);
        }

        public void AddAntiParasiticTreatment(AntiParasiticTreatment treatment)
        {
            AntiParasiticTreatments.Add(treatment);
        }

        public void AddChronicDisease(ChronicDisease disease)
        {
            if (!ChronicDiseases.Any(d => d.Type == disease.Type))
            {
                ChronicDiseases.Add(disease);
            }
        }

        public void AddSurgery(string surgeryDescription)
        {
            PastSurgeries.Add($"{DateTime.Now:dd.MM.yyyy}: {surgeryDescription}");
        }

        public List<VaccinationRecord> GetOverdueVaccinations()
        {
            return Vaccinations.Where(v => v.IsOverdue()).ToList();
        }

        public bool HasChronicDisease(ChronicDiseaseType type)
        {
            return ChronicDiseases.Any(d => d.Type == type);
        }

        public bool HasAllergies()
        {
            return !string.IsNullOrWhiteSpace(Allergies);
        }
    }
}