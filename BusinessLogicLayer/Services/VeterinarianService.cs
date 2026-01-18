using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
    public class VeterinarianService
    {
        private List<Veterinarian> _vetsList;
        private int _nextVetId = 1;

        public VeterinarianService()
        {
            _vetsList = new List<Veterinarian>();
        }

        public List<Veterinarian> GetAll() => _vetsList;

        public Veterinarian GetById(int vetId) => _vetsList.FirstOrDefault(v => v.Id == vetId);

        public List<Veterinarian> GetBySpecialization(VeterinarianSpecialization spec) =>
            _vetsList.Where(v => v.Specialization == spec).ToList();

        public OperationResult Add(string fullName, VeterinarianSpecialization specialization,
            int experienceYears, string phone = "", string email = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullName))
                    return OperationResult.Fail("ПІБ ветеринара не може бути порожнім");

                if (experienceYears < 0)
                    return OperationResult.Fail("Досвід не може бути від'ємним");

                var newVet = new Veterinarian(fullName, specialization, experienceYears)
                {
                    Id = _nextVetId++,
                    Phone = phone,
                    Email = email
                };

                _vetsList.Add(newVet);
                return OperationResult.Ok(newVet);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Update(Veterinarian updatedVet)
        {
            try
            {
                if (updatedVet == null)
                    return OperationResult.Fail("Ветеринар не може бути null");

                var existingVet = GetById(updatedVet.Id);
                if (existingVet == null)
                    return OperationResult.Fail("Ветеринара не знайдено");

                existingVet.FullName = updatedVet.FullName;
                existingVet.Specialization = updatedVet.Specialization;
                existingVet.ExperienceYears = updatedVet.ExperienceYears;
                existingVet.Phone = updatedVet.Phone;
                existingVet.Email = updatedVet.Email;

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Delete(int vetId)
        {
            try
            {
                var vetToRemove = GetById(vetId);
                if (vetToRemove == null)
                    return OperationResult.Fail("Ветеринара не знайдено");

                _vetsList.Remove(vetToRemove);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public List<Veterinarian> Search(string searchQuery)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return _vetsList;

                searchQuery = searchQuery.ToLower();
                return _vetsList.Where(v =>
                    v.FullName.ToLower().Contains(searchQuery) ||
                    (v.Phone != null && v.Phone.Contains(searchQuery)) ||
                    (v.Email != null && v.Email.ToLower().Contains(searchQuery))
                ).ToList();
            }
            catch
            {
                return new List<Veterinarian>();
            }
        }

        public void LoadVeterinarians(List<Veterinarian> vetsData)
        {
            _vetsList = vetsData ?? new List<Veterinarian>();
            _nextVetId = _vetsList.Any() ? _vetsList.Max(v => v.Id) + 1 : 1;
        }
    }
}