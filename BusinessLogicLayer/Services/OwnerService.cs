using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{

    public class OwnerService
    {
        private List<Owner> _owners;
        private int _nextId = 1;

        public OwnerService()
        {
            _owners = new List<Owner>();
        }

        public List<Owner> GetAll() => _owners;

        public Owner GetById(int id) => _owners.FirstOrDefault(o => o.Id == id);


        public OperationResult Add(string fullName, string phone, string email, string address)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullName))
                    return OperationResult.Fail("ПІБ не може бути порожнім");

                if (string.IsNullOrWhiteSpace(phone))
                    return OperationResult.Fail("Телефон не може бути порожнім");

                if (string.IsNullOrWhiteSpace(email))
                    return OperationResult.Fail("Email не може бути порожнім");

                if (string.IsNullOrWhiteSpace(address))
                    return OperationResult.Fail("Адреса не може бути порожньою");

                if (_owners.Any(o => o.Phone == phone))
                    return OperationResult.Fail("Власник з таким телефоном вже існує");

                if (_owners.Any(o => o.Email.ToLower() == email.ToLower()))
                    return OperationResult.Fail("Власник з таким email вже існує");

                var owner = new Owner(fullName, phone, email, address)
                {
                    Id = _nextId++
                };

                _owners.Add(owner);
                return OperationResult.Ok(owner);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка при додаванні власника: {ex.Message}");
            }
        }
        public OperationResult Update(Owner owner)
        {
            try
            {
                if (owner == null)
                    return OperationResult.Fail("Власник не може бути null");

                var existing = GetById(owner.Id);
                if (existing == null)
                    return OperationResult.Fail("Власника не знайдено");

                if (_owners.Any(o => o.Id != owner.Id && o.Phone == owner.Phone))
                    return OperationResult.Fail("Власник з таким телефоном вже існує");

                if (_owners.Any(o => o.Id != owner.Id && o.Email.ToLower() == owner.Email.ToLower()))
                    return OperationResult.Fail("Власник з таким email вже існує");

                existing.FullName = owner.FullName;
                existing.Phone = owner.Phone;
                existing.Email = owner.Email;
                existing.Address = owner.Address;

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка при оновленні власника: {ex.Message}");
            }
        }
        public OperationResult Delete(int id)
        {
            try
            {
                var owner = GetById(id);
                if (owner == null)
                    return OperationResult.Fail("Власника не знайдено");

                _owners.Remove(owner);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка при видаленні власника: {ex.Message}");
            }
        }

        public List<Owner> Search(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return _owners;

                query = query.ToLower();
                return _owners.Where(o =>
                    o.FullName.ToLower().Contains(query) ||
                    o.Phone.Contains(query) ||
                    o.Email.ToLower().Contains(query) ||
                    o.Address.ToLower().Contains(query)
                ).ToList();
            }
            catch (Exception)
            {
                return new List<Owner>();
            }
        }

        public void LoadOwners(List<Owner> owners)
        {
            _owners = owners ?? new List<Owner>();
            _nextId = _owners.Any() ? _owners.Max(o => o.Id) + 1 : 1;
        }

        public int GetPetCount(int ownerId, List<Pet> allPets)
        {
            return allPets.Count(p => p.OwnerId == ownerId);
        }

        public bool CanDelete(int ownerId, List<Pet> allPets)
        {
            return !allPets.Any(p => p.OwnerId == ownerId);
        }
    }
}