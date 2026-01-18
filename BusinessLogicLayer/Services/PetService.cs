using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;

namespace BusinessLogicLayer.Services
{
    public class PetService
    {
        private List<Pet> _petsList;
        private int _nextPetId = 1;
        private OwnerService _ownerManager;

        public PetService(OwnerService ownerManager)
        {
            _petsList = new List<Pet>();
            _ownerManager = ownerManager;
        }

        public List<Pet> GetAll() => _petsList;

        public Pet GetById(int petId) => _petsList.FirstOrDefault(p => p.Id == petId);

        public List<Pet> GetByOwnerId(int ownerId) => _petsList.Where(p => p.OwnerId == ownerId).ToList();

        public OperationResult Add(string petName, string species, string breed, int age,
            PetGender gender, int ownerId, double weight = 0, string color = "", string marks = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(petName))
                    return OperationResult.Fail("Ім'я тварини не може бути порожнім");

                if (string.IsNullOrWhiteSpace(species))
                    return OperationResult.Fail("Вид тварини не може бути порожнім");

                if (age < 0)
                    return OperationResult.Fail("Вік не може бути від'ємним");

                var petOwner = _ownerManager.GetById(ownerId);
                if (petOwner == null)
                    return OperationResult.Fail("Власника з таким ID не знайдено");

                var newPet = new Pet(petName, species, breed, age, gender, ownerId)
                {
                    Id = _nextPetId++,
                    Weight = weight,
                    Color = color,
                    SpecialMarks = marks
                };

                _petsList.Add(newPet);
                return OperationResult.Ok(newPet);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Update(Pet updatedPet)
        {
            try
            {
                if (updatedPet == null)
                    return OperationResult.Fail("Тварина не може бути null");

                var existingPet = GetById(updatedPet.Id);
                if (existingPet == null)
                    return OperationResult.Fail("Тварину не знайдено");

                existingPet.Name = updatedPet.Name;
                existingPet.Species = updatedPet.Species;
                existingPet.Breed = updatedPet.Breed;
                existingPet.Age = updatedPet.Age;
                existingPet.Gender = updatedPet.Gender;
                existingPet.Weight = updatedPet.Weight;
                existingPet.Color = updatedPet.Color;
                existingPet.SpecialMarks = updatedPet.SpecialMarks;

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Delete(int petId)
        {
            try
            {
                var petToRemove = GetById(petId);
                if (petToRemove == null)
                    return OperationResult.Fail("Тварину не знайдено");

                _petsList.Remove(petToRemove);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public List<Pet> Search(string searchQuery)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return _petsList;

                searchQuery = searchQuery.ToLower();
                return _petsList.Where(p =>
                    p.Name.ToLower().Contains(searchQuery) ||
                    p.Species.ToLower().Contains(searchQuery) ||
                    p.Breed.ToLower().Contains(searchQuery)
                ).ToList();
            }
            catch
            {
                return new List<Pet>();
            }
        }

        public void LoadPets(List<Pet> petsData)
        {
            _petsList = petsData ?? new List<Pet>();
            _nextPetId = _petsList.Any() ? _petsList.Max(p => p.Id) + 1 : 1;
        }
    }
}