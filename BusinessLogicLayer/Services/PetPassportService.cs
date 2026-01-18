using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
    public class PetPassportService
    {
        private List<PetPassport> _passportsList;
        private int _nextPassportId = 1;
        private PetService _petManager;

        public PetPassportService(PetService petManager)
        {
            _passportsList = new List<PetPassport>();
            _petManager = petManager;
        }

        public List<PetPassport> GetAll() => _passportsList;

        public PetPassport GetById(int passportId) => _passportsList.FirstOrDefault(p => p.Id == passportId);

        public PetPassport GetByPetId(int petId) => _passportsList.FirstOrDefault(p => p.PetId == petId);

        public PetPassport GetByPassportNumber(string passportNum) =>
            _passportsList.FirstOrDefault(p => p.PassportNumber == passportNum);

        public OperationResult Create(int petId)
        {
            try
            {
                var targetPet = _petManager.GetById(petId);
                if (targetPet == null)
                    return OperationResult.Fail("Тварину не знайдено");

                if (GetByPetId(petId) != null)
                    return OperationResult.Fail("Паспорт для цієї тварини вже існує");

                string passportNum = GeneratePassportNumber();
                var newPassport = new PetPassport(petId, passportNum)
                {
                    Id = _nextPassportId++
                };

                _passportsList.Add(newPassport);
                return OperationResult.Ok(newPassport);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult AddVaccination(int passportId, VaccineType vaccineType,
            string vaccineName, DateTime nextDueDate, int vetId, string batchNum = "")
        {
            try
            {
                var targetPassport = GetById(passportId);
                if (targetPassport == null)
                    return OperationResult.Fail("Паспорт не знайдено");

                var newVaccination = new VaccinationRecord(vaccineType, vaccineName, nextDueDate, vetId)
                {
                    Id = targetPassport.Vaccinations.Count + 1,
                    BatchNumber = batchNum
                };

                targetPassport.AddVaccination(newVaccination);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult AddAntiParasiticTreatment(int passportId, string preparationName,
            DateTime nextDueDate, int vetId)
        {
            try
            {
                var targetPassport = GetById(passportId);
                if (targetPassport == null)
                    return OperationResult.Fail("Паспорт не знайдено");

                var newTreatment = new AntiParasiticTreatment(preparationName, nextDueDate, vetId)
                {
                    Id = targetPassport.AntiParasiticTreatments.Count + 1
                };

                targetPassport.AddAntiParasiticTreatment(newTreatment);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult AddChronicDisease(int passportId, ChronicDiseaseType diseaseType,
            string description, string restrictions)
        {
            try
            {
                var targetPassport = GetById(passportId);
                if (targetPassport == null)
                    return OperationResult.Fail("Паспорт не знайдено");

                var newDisease = new ChronicDisease(diseaseType, description, restrictions)
                {
                    Id = targetPassport.ChronicDiseases.Count + 1
                };

                targetPassport.AddChronicDisease(newDisease);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult AddSurgery(int passportId, string surgeryDescription)
        {
            try
            {
                var targetPassport = GetById(passportId);
                if (targetPassport == null)
                    return OperationResult.Fail("Паспорт не знайдено");

                targetPassport.AddSurgery(surgeryDescription);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult SetAllergies(int passportId, string allergiesInfo)
        {
            try
            {
                var targetPassport = GetById(passportId);
                if (targetPassport == null)
                    return OperationResult.Fail("Паспорт не знайдено");

                targetPassport.Allergies = allergiesInfo;
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public List<PetPassport> GetPassportsWithOverdueVaccinations()
        {
            return _passportsList.Where(p => p.GetOverdueVaccinations().Any()).ToList();
        }

        private string GeneratePassportNumber()
        {
            return $"VP{DateTime.Now:yyyyMMdd}{_nextPassportId:D4}";
        }

        public void LoadPassports(List<PetPassport> passportsData)
        {
            _passportsList = passportsData ?? new List<PetPassport>();
            _nextPassportId = _passportsList.Any() ? _passportsList.Max(p => p.Id) + 1 : 1;
        }
    }
}