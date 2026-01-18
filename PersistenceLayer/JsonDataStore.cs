using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace PersistenceLayer
{
    public class JsonDataStore
    {
        private readonly string _storageDirectory;
        private readonly JsonSerializerOptions _serializerOptions;

        public JsonDataStore(string storageDirectory = "Data")
        {
            _storageDirectory = storageDirectory;
            _serializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

            if (!Directory.Exists(_storageDirectory))
                Directory.CreateDirectory(_storageDirectory);
        }

        public void SaveOwners(List<Owner> ownersData)
        {
            var jsonContent = JsonSerializer.Serialize(ownersData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "owners.json"), jsonContent);
        }

        public List<Owner> LoadOwners()
        {
            var filePath = Path.Combine(_storageDirectory, "owners.json");
            if (!File.Exists(filePath)) return new List<Owner>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Owner>>(jsonContent) ?? new List<Owner>();
            }
            catch
            {
                return new List<Owner>();
            }
        }

        public void SavePets(List<Pet> petsData)
        {
            var jsonContent = JsonSerializer.Serialize(petsData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "pets.json"), jsonContent);
        }

        public List<Pet> LoadPets()
        {
            var filePath = Path.Combine(_storageDirectory, "pets.json");
            if (!File.Exists(filePath)) return new List<Pet>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Pet>>(jsonContent) ?? new List<Pet>();
            }
            catch
            {
                return new List<Pet>();
            }
        }

        public void SaveVisits(List<Visit> visitsData)
        {
            var jsonContent = JsonSerializer.Serialize(visitsData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "visits.json"), jsonContent);
        }

        public List<Visit> LoadVisits()
        {
            var filePath = Path.Combine(_storageDirectory, "visits.json");
            if (!File.Exists(filePath)) return new List<Visit>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Visit>>(jsonContent) ?? new List<Visit>();
            }
            catch
            {
                return new List<Visit>();
            }
        }

        public void SaveProcedures(List<Procedure> proceduresData)
        {
            var jsonContent = JsonSerializer.Serialize(proceduresData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "procedures.json"), jsonContent);
        }

        public List<Procedure> LoadProcedures()
        {
            var filePath = Path.Combine(_storageDirectory, "procedures.json");
            if (!File.Exists(filePath)) return new List<Procedure>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Procedure>>(jsonContent) ?? new List<Procedure>();
            }
            catch
            {
                return new List<Procedure>();
            }
        }

        public void SaveVeterinarians(List<Veterinarian> vetsData)
        {
            var jsonContent = JsonSerializer.Serialize(vetsData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "veterinarians.json"), jsonContent);
        }

        public List<Veterinarian> LoadVeterinarians()
        {
            var filePath = Path.Combine(_storageDirectory, "veterinarians.json");
            if (!File.Exists(filePath)) return new List<Veterinarian>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Veterinarian>>(jsonContent) ?? new List<Veterinarian>();
            }
            catch
            {
                return new List<Veterinarian>();
            }
        }

        public void SavePassports(List<PetPassport> passportsData)
        {
            var jsonContent = JsonSerializer.Serialize(passportsData, _serializerOptions);
            File.WriteAllText(Path.Combine(_storageDirectory, "passports.json"), jsonContent);
        }

        public List<PetPassport> LoadPassports()
        {
            var filePath = Path.Combine(_storageDirectory, "passports.json");
            if (!File.Exists(filePath)) return new List<PetPassport>();

            try
            {
                var jsonContent = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<PetPassport>>(jsonContent) ?? new List<PetPassport>();
            }
            catch
            {
                return new List<PetPassport>();
            }
        }
    }
}