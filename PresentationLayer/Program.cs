using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;
using PersistenceLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace PresentationLayer
{
    class Program
    {
        private static OwnerService _ownerManager;
        private static PetService _petManager;
        private static VisitService _visitManager;
        private static ProcedureService _procedureManager;
        private static VeterinarianService _vetManager;
        private static PetPassportService _passportManager;
        private static CalculationService _calculationManager;
        private static StatisticsService _statisticsManager;
        private static JsonDataStore _dataStorage;

        private static string _currentUserName = "admin";
        private static string _currentUserRole = "Admin";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            InitializeAllServices();
            LoadAllData();

            bool shouldExit = false;
            while (!shouldExit)
            {
                Console.Clear();
                Console.WriteLine("╔══════════════════════════════════════════════╗");
                Console.WriteLine("║            ВЕТЕРИНАРНА КЛІНІКА               ║");
                Console.WriteLine("╚══════════════════════════════════════════════╝");
                Console.WriteLine($"Користувач: {_currentUserName} ({_currentUserRole})");
                Console.WriteLine();

                shouldExit = _currentUserRole switch
                {
                    "Admin" => ShowAdminMenu(),
                    "Veterinarian" => ShowVeterinarianMenu(),
                    "Receptionist" => ShowReceptionistMenu(),
                    _ => true
                };
            }

            SaveAllData();
        }

        static void InitializeAllServices()
        {
            _ownerManager = new OwnerService();
            _petManager = new PetService(_ownerManager);
            _procedureManager = new ProcedureService();
            _vetManager = new VeterinarianService();
            _visitManager = new VisitService(_petManager, _vetManager, _procedureManager);
            _passportManager = new PetPassportService(_petManager);
            _calculationManager = new CalculationService(_procedureManager);
            _statisticsManager = new StatisticsService(_visitManager, _vetManager, _procedureManager, _calculationManager);
            _dataStorage = new JsonDataStore();
        }

        static void LoadAllData()
        {
            _ownerManager.LoadOwners(_dataStorage.LoadOwners());
            _petManager.LoadPets(_dataStorage.LoadPets());
            _procedureManager.LoadProcedures(_dataStorage.LoadProcedures());
            _vetManager.LoadVeterinarians(_dataStorage.LoadVeterinarians());
            _visitManager.LoadVisits(_dataStorage.LoadVisits());
            _passportManager.LoadPassports(_dataStorage.LoadPassports());
        }

        static void SaveAllData()
        {
            _dataStorage.SaveOwners(_ownerManager.GetAll());
            _dataStorage.SavePets(_petManager.GetAll());
            _dataStorage.SaveProcedures(_procedureManager.GetAll());
            _dataStorage.SaveVeterinarians(_vetManager.GetAll());
            _dataStorage.SaveVisits(_visitManager.GetAll());
            _dataStorage.SavePassports(_passportManager.GetAll());
        }

        static bool ShowAdminMenu()
        {
            Console.WriteLine("═══ МЕНЮ АДМІНІСТРАТОРА ═══");
            Console.WriteLine();
            Console.WriteLine("1. Управління власниками");
            Console.WriteLine("2. Управління тваринами");
            Console.WriteLine("3. Управління візитами");
            Console.WriteLine("4. Управління процедурами");
            Console.WriteLine("5. Управління ветеринарами");
            Console.WriteLine("6. Ветеринарні паспорти");
            Console.WriteLine("7. Статистика клініки");
            Console.WriteLine("8. Зберегти дані");
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть опцію: ");

            string userChoice = Console.ReadLine() ?? "";

            switch (userChoice)
            {
                case "1": ManageOwners(); break;
                case "2": ManagePets(); break;
                case "3": ManageVisits(); break;
                case "4": ManageProcedures(); break;
                case "5": ManageVeterinarians(); break;
                case "6": ManagePassports(); break;
                case "7": ShowStatistics(); break;
                case "8": SaveAllData(); Console.WriteLine("\n✓ Дані збережено!"); Console.ReadKey(); break;
                case "0": return true;
            }

            return false;
        }

        static bool ShowVeterinarianMenu()
        {
            Console.WriteLine("═══ МЕНЮ ВЕТЕРИНАРА ═══");
            Console.WriteLine();
            Console.WriteLine("1. Мої візити");
            Console.WriteLine("2. Почати візит");
            Console.WriteLine("3. Завершити візит");
            Console.WriteLine("4. Переглянути паспорт тварини");
            Console.WriteLine("5. Додати запис в паспорт");
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть опцію: ");

            string userChoice = Console.ReadLine() ?? "";

            switch (userChoice)
            {
                case "1": ShowMyVisits(); break;
                case "2": StartVisit(); break;
                case "3": CompleteVisit(); break;
                case "4": ViewPetPassport(); break;
                case "5": AddPassportEntry(); break;
                case "0": return true;
            }

            return false;
        }

        static bool ShowReceptionistMenu()
        {
            Console.WriteLine("═══ МЕНЮ РЕЄСТРАТОРА ═══");
            Console.WriteLine();
            Console.WriteLine("1. Зареєструвати власника");
            Console.WriteLine("2. Зареєструвати тварину");
            Console.WriteLine("3. Створити візит");
            Console.WriteLine("4. Переглянути візити");
            Console.WriteLine("5. Скасувати візит");
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть опцію: ");

            string userChoice = Console.ReadLine() ?? "";

            switch (userChoice)
            {
                case "1": AddOwner(); break;
                case "2": AddPet(); break;
                case "3": CreateVisit(); break;
                case "4": ViewAllVisits(); break;
                case "5": CancelVisit(); break;
                case "0": return true;
            }

            return false;
        }

        static void ManageOwners()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ УПРАВЛІННЯ ВЛАСНИКАМИ ═══\n");
                Console.WriteLine("1. Додати власника");
                Console.WriteLine("2. Переглянути всіх власників");
                Console.WriteLine("3. Знайти власника");
                Console.WriteLine("4. Редагувати власника");
                Console.WriteLine("5. Видалити власника");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": AddOwner(); break;
                    case "2": ViewAllOwners(); break;
                    case "3": SearchOwner(); break;
                    case "4": EditOwner(); break;
                    case "5": DeleteOwner(); break;
                    case "0": return;
                }
            }
        }

        static void AddOwner()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ВЛАСНИКА ═══\n");

            Console.Write("ПІБ: ");
            string ownerName = Console.ReadLine() ?? "";

            Console.Write("Телефон: ");
            string phoneNum = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string emailAddr = Console.ReadLine() ?? "";

            Console.Write("Адреса: ");
            string homeAddr = Console.ReadLine() ?? "";

            var addResult = _ownerManager.Add(ownerName, phoneNum, emailAddr, homeAddr);

            if (addResult.Success)
            {
                var newOwner = (Owner)addResult.Data;
                Console.WriteLine($"\n✓ Власника додано! ID: {newOwner.Id}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ Помилка: {addResult.Data}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void ViewAllOwners()
        {
            Console.Clear();
            Console.WriteLine("═══ ВСІ ВЛАСНИКИ ═══\n");

            var allOwners = _ownerManager.GetAll();

            if (allOwners.Count == 0)
            {
                Console.WriteLine("Власників не знайдено.");
            }
            else
            {
                foreach (var owner in allOwners)
                {
                    Console.WriteLine($" ID: {owner.Id,-3} | {owner.FullName,-30} ");
                    Console.ResetColor();
                    Console.WriteLine($" {owner.Phone}");
                    Console.WriteLine($" {owner.Email}");
                    Console.WriteLine($" {owner.Address}");
                    Console.WriteLine($" Зареєстровано: {owner.RegistrationDate:dd.MM.yyyy}");

                    var ownerPets = _petManager.GetByOwnerId(owner.Id);
                    Console.WriteLine($" Тварин: {ownerPets.Count}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
        // Продовження Program.cs

        static void SearchOwner()
        {
            Console.Clear();
            Console.WriteLine("═══ ПОШУК ВЛАСНИКА ═══\n");
            Console.Write("Введіть пошуковий запит (ПІБ/телефон/email): ");
            string searchQuery = Console.ReadLine() ?? "";

            var foundOwners = _ownerManager.Search(searchQuery);

            Console.WriteLine($"\nЗнайдено: {foundOwners.Count}\n");

            foreach (var owner in foundOwners)
            {
                Console.WriteLine($"ID: {owner.Id} │ {owner.FullName} │ {owner.Phone}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void EditOwner()
        {
            Console.Clear();
            Console.WriteLine("═══ РЕДАГУВАТИ ВЛАСНИКА ═══\n");
            Console.Write("Введіть ID власника: ");

            if (!int.TryParse(Console.ReadLine(), out int ownerId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetOwner = _ownerManager.GetById(ownerId);
            if (targetOwner == null)
            {
                Console.WriteLine("Власника не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nПоточні дані:");
            Console.WriteLine($"ПІБ: {targetOwner.FullName}");
            Console.WriteLine($"Телефон: {targetOwner.Phone}");
            Console.WriteLine($"Email: {targetOwner.Email}");
            Console.WriteLine($"Адреса: {targetOwner.Address}");

            Console.Write("\nНове ПІБ (Enter - без змін): ");
            string updatedName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(updatedName))
                targetOwner.FullName = updatedName;

            Console.Write("Новий телефон (Enter - без змін): ");
            string updatedPhone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(updatedPhone))
                targetOwner.Phone = updatedPhone;

            Console.Write("Новий email (Enter - без змін): ");
            string updatedEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(updatedEmail))
                targetOwner.Email = updatedEmail;

            Console.Write("Нова адреса (Enter - без змін): ");
            string updatedAddr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(updatedAddr))
                targetOwner.Address = updatedAddr;

            var updateResult = _ownerManager.Update(targetOwner);

            if (updateResult.Success)
            {
                Console.WriteLine("\n✓ Дані оновлено!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ Помилка: {updateResult.Data}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void DeleteOwner()
        {
            Console.Clear();
            Console.WriteLine("═══ ВИДАЛИТИ ВЛАСНИКА ═══\n");
            Console.Write("Введіть ID власника: ");

            if (int.TryParse(Console.ReadLine(), out int ownerId))
            {
                var targetOwner = _ownerManager.GetById(ownerId);
                if (targetOwner != null)
                {
                    Console.WriteLine($"\nВласник: {targetOwner.FullName}");
                    Console.Write("Ви впевнені? (y/n): ");
                    Console.ResetColor();

                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        var deleteResult = _ownerManager.Delete(ownerId);
                        if (deleteResult.Success)
                        {
                            Console.WriteLine("✓ Власника видалено!");
                            Console.ResetColor();
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Власника не знайдено!");
                }
            }

            Console.ReadKey();
        }

        static void ManagePets()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ УПРАВЛІННЯ ТВАРИНАМИ ═══\n");
                Console.WriteLine("1. Додати тварину");
                Console.WriteLine("2. Переглянути всіх тварин");
                Console.WriteLine("3. Знайти тварину");
                Console.WriteLine("4. Редагувати тварину");
                Console.WriteLine("5. Видалити тварину");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": AddPet(); break;
                    case "2": ViewAllPets(); break;
                    case "3": SearchPet(); break;
                    case "4": EditPet(); break;
                    case "5": DeletePet(); break;
                    case "0": return;
                }
            }
        }

        static void AddPet()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ТВАРИНУ ═══\n");

            Console.Write("ID власника: ");
            if (!int.TryParse(Console.ReadLine(), out int ownerId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Ім'я тварини: ");
            string petName = Console.ReadLine() ?? "";

            Console.Write("Вид (собака/кіт/інше): ");
            string petSpecies = Console.ReadLine() ?? "";

            Console.Write("Порода: ");
            string petBreed = Console.ReadLine() ?? "";

            Console.Write("Вік (років): ");
            if (!int.TryParse(Console.ReadLine(), out int petAge))
            {
                Console.WriteLine("Невірний вік!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nСтать:");
            Console.WriteLine("1. Самець");
            Console.WriteLine("2. Самка");
            Console.Write("Оберіть: ");
            PetGender petGender = Console.ReadLine() == "2" ? PetGender.Female : PetGender.Male;

            Console.Write("\nВага (кг, Enter - пропустити): ");
            double.TryParse(Console.ReadLine(), out double petWeight);

            Console.Write("Колір (Enter - пропустити): ");
            string petColor = Console.ReadLine() ?? "";

            Console.Write("Особливі прикмети (Enter - пропустити): ");
            string specialMarks = Console.ReadLine() ?? "";

            var addResult = _petManager.Add(petName, petSpecies, petBreed, petAge, petGender, ownerId, petWeight, petColor, specialMarks);

            if (addResult.Success)
            {
                var newPet = (Pet)addResult.Data;
                Console.WriteLine($"\n✓ Тварину додано! ID: {newPet.Id}");
                Console.ResetColor();

                Console.Write("\nСтворити ветеринарний паспорт? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    var passportResult = _passportManager.Create(newPet.Id);
                    if (passportResult.Success)
                    {
                        var newPassport = (PetPassport)passportResult.Data;
                        Console.WriteLine($"✓ Паспорт створено! Номер: {newPassport.PassportNumber}");
                    }
                }
            }
            else
            {

                Console.WriteLine($"\n✗ Помилка: {addResult.Data}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void ViewAllPets()
        {
            Console.Clear();
            Console.WriteLine("═══ ВСІ ТВАРИНИ ═══\n");

            var allPets = _petManager.GetAll();

            if (allPets.Count == 0)
            {
                Console.WriteLine("Тварин не знайдено.");
            }
            else
            {
                foreach (var pet in allPets)
                {
                    var petOwner = _ownerManager.GetById(pet.OwnerId);
                    var petPassport = _passportManager.GetByPetId(pet.Id);
                    Console.WriteLine($" ID: {pet.Id,-3} | {pet.Name,-30} ");
                    Console.ResetColor();
                    Console.WriteLine($"  Вид: {pet.Species} | Порода: {pet.Breed}");
                    Console.WriteLine($"  Вік: {pet.Age} років | Стать: {(pet.Gender == PetGender.Male ? "Самець" : "Самка")}");
                    if (pet.Weight > 0)
                        Console.WriteLine($"   Вага: {pet.Weight} кг");
                    Console.WriteLine($"  Власник: {petOwner?.FullName ?? "Невідомо"}");
                    if (petPassport != null)
                        Console.WriteLine($"  Паспорт: {petPassport.PassportNumber}");
                    Console.WriteLine();
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void SearchPet()
        {
            Console.Clear();
            Console.WriteLine("═══ ПОШУК ТВАРИНИ ═══\n");
            Console.Write("Введіть пошуковий запит (ім'я/вид/порода): ");
            string searchQuery = Console.ReadLine() ?? "";

            var foundPets = _petManager.Search(searchQuery);

            Console.WriteLine($"\nЗнайдено: {foundPets.Count}\n");

            foreach (var pet in foundPets)
            {
                var petOwner = _ownerManager.GetById(pet.OwnerId);
                Console.WriteLine($"ID: {pet.Id} │ {pet.Name} │ {pet.Species} │ Власник: {petOwner?.FullName}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void EditPet()
        {
            Console.Clear();
            Console.WriteLine("═══ РЕДАГУВАТИ ТВАРИНУ ═══\n");
            Console.Write("Введіть ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetPet = _petManager.GetById(petId);
            if (targetPet == null)
            {
                Console.WriteLine("Тварину не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nПоточні дані:");
            Console.WriteLine($"Ім'я: {targetPet.Name}");
            Console.WriteLine($"Вага: {targetPet.Weight} кг");

            Console.Write("\nНове ім'я (Enter - без змін): ");
            string updatedName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(updatedName))
                targetPet.Name = updatedName;

            Console.Write("Нова вага (Enter - без змін): ");
            if (double.TryParse(Console.ReadLine(), out double updatedWeight))
                targetPet.Weight = updatedWeight;

            Console.Write("Новий вік (Enter - без змін): ");
            if (int.TryParse(Console.ReadLine(), out int updatedAge))
                targetPet.Age = updatedAge;

            var updateResult = _petManager.Update(targetPet);

            if (updateResult.Success)
            {
                Console.WriteLine("\n✓ Дані оновлено!");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void DeletePet()
        {
            Console.Clear();
            Console.WriteLine("═══ ВИДАЛИТИ ТВАРИНУ ═══\n");
            Console.Write("Введіть ID тварини: ");

            if (int.TryParse(Console.ReadLine(), out int petId))
            {
                var targetPet = _petManager.GetById(petId);
                if (targetPet != null)
                {
                    Console.WriteLine($"\nТварина: {targetPet.Name}");
                    Console.Write("Ви впевнені? (y/n): ");
                    Console.ResetColor();

                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        _petManager.Delete(petId);
                        Console.WriteLine("✓ Тварину видалено!");
                        Console.ResetColor();
                    }
                }
            }

            Console.ReadKey();
        }

        static void ManageVisits()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ УПРАВЛІННЯ ВІЗИТАМИ ═══\n");
                Console.WriteLine("1. Створити візит");
                Console.WriteLine("2. Переглянути всі візити");
                Console.WriteLine("3. Змінити статус візиту");
                Console.WriteLine("4. Додати процедуру до візиту");
                Console.WriteLine("5. Завершити візит");
                Console.WriteLine("6. Скасувати візит");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": CreateVisit(); break;
                    case "2": ViewAllVisits(); break;
                    case "3": ChangeVisitStatus(); break;
                    case "4": AddProcedureToVisit(); break;
                    case "5": CompleteVisit(); break;
                    case "6": CancelVisit(); break;
                    case "0": return;
                }
            }
        }

        static void CreateVisit()
        {
            Console.Clear();
            Console.WriteLine("═══ СТВОРИТИ ВІЗИТ ═══\n");

            Console.Write("ID тварини: ");
            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetPet = _petManager.GetById(petId);
            if (targetPet == null)
            {
                Console.WriteLine("Тварину не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nТварина: {targetPet.Name} ({targetPet.Species})");

            Console.Write("\nID ветеринара: ");
            if (!int.TryParse(Console.ReadLine(), out int vetId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetVet = _vetManager.GetById(vetId);
            if (targetVet == null)
            {
                Console.WriteLine("Ветеринара не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Ветеринар: {targetVet.FullName} ({GetSpecializationName(targetVet.Specialization)})");

            Console.Write($"\nНомер кабінету (1-{ClinicConfiguration.MaxCabinets}): ");
            if (!int.TryParse(Console.ReadLine(), out int cabinetNum))
            {
                Console.WriteLine("Невірний номер!");
                Console.ReadKey();
                return;
            }

            var createResult = _visitManager.Create(petId, vetId, cabinetNum);

            if (createResult.Success)
            {
                var newVisit = (Visit)createResult.Data;
                Console.WriteLine($"\n✓ Візит створено! ID: {newVisit.Id}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ Помилка: {createResult.Data}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void ViewAllVisits()
        {
            Console.Clear();
            Console.WriteLine("═══ ВСІ ВІЗИТИ ═══\n");

            var allVisits = _visitManager.GetAll();

            if (allVisits.Count == 0)
            {
                Console.WriteLine("Візитів не знайдено.");
            }
            else
            {
                foreach (var visit in allVisits)
                {
                    DisplayVisitInfo(visit);
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void DisplayVisitInfo(Visit visit)
        {
            var visitPet = _petManager.GetById(visit.PetId);
            var visitVet = _vetManager.GetById(visit.VeterinarianId);

            Console.WriteLine($" ВІЗИТ ID: {visit.Id,-30} ");
            Console.ResetColor();

            Console.WriteLine($"   Тварина: {visitPet?.Name ?? "Невідомо"}");
            Console.WriteLine($"   Ветеринар: {visitVet?.FullName ?? "Невідомо"}");
            Console.WriteLine($"   Кабінет: {visit.CabinetNumber}");
            Console.WriteLine($"   Дата: {visit.VisitDate:dd.MM.yyyy HH:mm}");

            Console.ForegroundColor = GetVisitStatusColor(visit.Status);
            Console.WriteLine($"   Статус: {GetVisitStatusName(visit.Status)}");
            Console.ResetColor();

            if (visit.ProcedureIds.Count > 0)
            {
                Console.WriteLine($"  Процедур: {visit.ProcedureIds.Count}");
            }

            if (visit.Status == VisitStatus.Completed)
            {
                Console.WriteLine($"  Вартість: {visit.TotalCost} грн");
                if (visit.GetDuration().TotalMinutes > 0)
                    Console.WriteLine($"  Тривалість: {visit.GetDuration().TotalMinutes:F0} хв");
            }

            Console.WriteLine();
        }

        static void ChangeVisitStatus()
        {
            Console.Clear();
            Console.WriteLine("═══ ЗМІНИТИ СТАТУС ВІЗИТУ ═══\n");
            Console.Write("ID візиту: ");

            if (!int.TryParse(Console.ReadLine(), out int visitId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetVisit = _visitManager.GetById(visitId);
            if (targetVisit == null)
            {
                Console.WriteLine("Візит не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nПоточний статус: {GetVisitStatusName(targetVisit.Status)}");
            Console.WriteLine("\nНовий статус:");
            Console.WriteLine("1. Зареєстрований");
            Console.WriteLine("2. В процесі");
            Console.WriteLine("3. Завершено");
            Console.WriteLine("4. Скасовано");
            Console.Write("Оберіть: ");

            VisitStatus newStatus = Console.ReadLine() switch
            {
                "2" => VisitStatus.InProgress,
                "3" => VisitStatus.Completed,
                "4" => VisitStatus.Cancelled,
                _ => VisitStatus.Registered
            };

            Console.Write("\nПримітка (Enter - пропустити): ");
            string statusNote = Console.ReadLine() ?? "";

            var changeResult = _visitManager.ChangeStatus(visitId, newStatus, statusNote);

            if (changeResult.Success)
            {
                Console.WriteLine("\n✓ Статус оновлено!");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void AddProcedureToVisit()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ПРОЦЕДУРУ ДО ВІЗИТУ ═══\n");
            Console.Write("ID візиту: ");

            if (!int.TryParse(Console.ReadLine(), out int visitId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nДоступні процедури:");
            var availableProcs = _procedureManager.GetAvailable();

            foreach (var proc in availableProcs.Take(10))
            {
                Console.WriteLine($"{proc.Id}. {proc.Name} - {proc.Cost} грн ({proc.DurationMinutes} хв)");
            }

            Console.Write("\nID процедури: ");
            if (!int.TryParse(Console.ReadLine(), out int procId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var addResult = _visitManager.AddProcedureToVisit(visitId, procId);

            if (addResult.Success)
            {
                Console.WriteLine("\n✓ Процедуру додано!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ {addResult.Data}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void CompleteVisit()
        {
            Console.Clear();
            Console.WriteLine("═══ ЗАВЕРШИТИ ВІЗИТ ═══\n");
            Console.Write("ID візиту: ");

            if (!int.TryParse(Console.ReadLine(), out int visitId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            var targetVisit = _visitManager.GetById(visitId);
            if (targetVisit == null)
            {
                Console.WriteLine("Візит не знайдено!");
                Console.ReadKey();
                return;
            }

            decimal totalCost = _calculationManager.CalculateVisitCost(targetVisit);
            Console.WriteLine($"\nРозрахункова вартість: {totalCost} грн");

            Console.Write("\nДіагноз: ");
            string diagnosis = Console.ReadLine() ?? "";

            Console.Write("Рекомендації: ");
            string recommendations = Console.ReadLine() ?? "";

            Console.Write("Фактична оплата (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal actualPayment))
            {
                Console.WriteLine("Невірна сума!");
                Console.ReadKey();
                return;
            }

            var completeResult = _visitManager.CompleteVisit(visitId, diagnosis, recommendations, actualPayment);

            if (completeResult.Success)
            {
                Console.WriteLine("\n✓ Візит завершено!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ {completeResult.Data}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void CancelVisit()
        {
            Console.Clear();
            Console.WriteLine("═══ СКАСУВАТИ ВІЗИТ ═══\n");
            Console.Write("ID візиту: ");

            if (!int.TryParse(Console.ReadLine(), out int visitId))
            {
                Console.WriteLine("Невірний ID!");
                Console.ReadKey();
                return;
            }

            Console.Write("Причина скасування: ");
            string cancelReason = Console.ReadLine() ?? "";

            var cancelResult = _visitManager.CancelVisit(visitId, cancelReason);

            if (cancelResult.Success)
            {
                Console.WriteLine("\n✓ Візит скасовано!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ {cancelResult.Data}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void ManageProcedures()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ УПРАВЛІННЯ ПРОЦЕДУРАМИ ═══\n");
                Console.WriteLine("1. Додати процедуру");
                Console.WriteLine("2. Переглянути всі процедури");
                Console.WriteLine("3. Заблокувати процедуру");
                Console.WriteLine("4. Розблокувати процедуру");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": AddProcedure(); break;
                    case "2": ViewAllProcedures(); break;
                    case "3": BlockProcedure(); break;
                    case "4": UnblockProcedure(); break;
                    case "0": return;
                }
            }
        }

        static void AddProcedure()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ПРОЦЕДУРУ ═══\n");

            Console.Write("Назва: ");
            string procName = Console.ReadLine() ?? "";

            Console.WriteLine("\nТип процедури:");
            Console.WriteLine("1. Діагностика");
            Console.WriteLine("2. Вакцинація");
            Console.WriteLine("3. Хірургія");
            Console.WriteLine("4. Терапія");
            Console.WriteLine("5. Профілактика");
            Console.WriteLine("6. Протипаразитарна");
            Console.Write("Оберіть: ");

            ProcedureType procType = Console.ReadLine() switch
            {
                "2" => ProcedureType.Vaccination,
                "3" => ProcedureType.Surgery,
                "4" => ProcedureType.Therapy,
                "5" => ProcedureType.Prevention,
                "6" => ProcedureType.AntiParasitic,
                _ => ProcedureType.Diagnostics
            };

            Console.Write("\nВартість (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal procCost))
            {
                Console.WriteLine("Невірна вартість!");
                Console.ReadKey();
                return;
            }

            Console.Write("Собівартість (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal selfCost))
            {
                Console.WriteLine("Невірна собівартість!");
                Console.ReadKey();
                return;
            }

            Console.Write("Тривалість (хвилин): ");
            if (!int.TryParse(Console.ReadLine(), out int durationMins))
            {
                Console.WriteLine("Невірна тривалість!");
                Console.ReadKey();
                return;
            }

            var addResult = _procedureManager.Add(procName, procType, procCost, selfCost, durationMins);

            if (addResult.Success)
            {
                var newProc = (Procedure)addResult.Data;
                Console.WriteLine($"\n✓ Процедуру додано! ID: {newProc.Id}");
                Console.WriteLine($"Прибуток: {newProc.GetProfit()} грн");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void ViewAllProcedures()
        {
            Console.Clear();
            Console.WriteLine("═══ ВСІ ПРОЦЕДУРИ ═══\n");

            var allProcs = _procedureManager.GetAll();

            if (allProcs.Count == 0)
            {
                Console.WriteLine("Процедур не знайдено.");
            }
            else
            {
                foreach (var proc in allProcs)
                {
                    Console.WriteLine($"ID: {proc.Id,-3} │ {proc.Name,-30} │ {proc.Cost,6} грн");
                    Console.ResetColor();
                    Console.WriteLine($"  Тип: {GetProcedureTypeName(proc.Type)} │ Час: {proc.DurationMinutes} хв");
                    Console.WriteLine($"  Прибуток: {proc.GetProfit()} грн");
                    if (proc.IsBlocked)
                        Console.WriteLine($"  ⚠️  ЗАБЛОКОВАНО: {proc.BlockReason}");
                    Console.WriteLine();
                }
            }

            Console.ReadKey();
        }

        static void BlockProcedure()
        {
            Console.Clear();
            Console.WriteLine("═══ ЗАБЛОКУВАТИ ПРОЦЕДУРУ ═══\n");
            Console.Write("ID процедури: ");

            if (int.TryParse(Console.ReadLine(), out int procId))
            {
                Console.Write("Причина блокування: ");
                string blockReason = Console.ReadLine() ?? "";

                var blockResult = _procedureManager.BlockProcedure(procId, blockReason);

                if (blockResult.Success)
                {
                    Console.WriteLine("\n✓ Процедуру заблоковано!");
                    Console.ResetColor();
                }
            }

            Console.ReadKey();
        }

        static void UnblockProcedure()
        {
            Console.Clear();
            Console.WriteLine("═══ РОЗБЛОКУВАТИ ПРОЦЕДУРУ ═══\n");
            Console.Write("ID процедури: ");

            if (int.TryParse(Console.ReadLine(), out int procId))
            {
                var unblockResult = _procedureManager.UnblockProcedure(procId);

                if (unblockResult.Success)
                {
                    Console.WriteLine("\n✓ Процедуру розблоковано!");
                    Console.ResetColor();
                }
            }

            Console.ReadKey();
        }
        static void ManageVeterinarians()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ УПРАВЛІННЯ ВЕТЕРИНАРАМИ ═══\n");
                Console.WriteLine("1. Додати ветеринара");
                Console.WriteLine("2. Переглянути всіх ветеринарів");
                Console.WriteLine("3. Статистика ветеринара");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": AddVeterinarian(); break;
                    case "2": ViewAllVeterinarians(); break;
                    case "3": ViewVeterinarianStatistics(); break;
                    case "0": return;
                }
            }
        }

        static void AddVeterinarian()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ВЕТЕРИНАРА ═══\n");

            Console.Write("ПІБ: ");
            string vetName = Console.ReadLine() ?? "";

            Console.WriteLine("\nСпеціалізація:");
            Console.WriteLine("1. Загальна практика");
            Console.WriteLine("2. Хірург");
            Console.WriteLine("3. Терапевт");
            Console.WriteLine("4. Дерматолог");
            Console.WriteLine("5. Офтальмолог");
            Console.WriteLine("6. Кардіолог");
            Console.Write("Оберіть: ");

            VeterinarianSpecialization vetSpec = Console.ReadLine() switch
            {
                "2" => VeterinarianSpecialization.Surgeon,
                "3" => VeterinarianSpecialization.Therapist,
                "4" => VeterinarianSpecialization.Dermatologist,
                "5" => VeterinarianSpecialization.Ophthalmologist,
                "6" => VeterinarianSpecialization.Cardiologist,
                _ => VeterinarianSpecialization.GeneralPractice
            };

            Console.Write("\nДосвід (років): ");
            if (!int.TryParse(Console.ReadLine(), out int experience))
            {
                Console.WriteLine("Невірний досвід!");
                Console.ReadKey();
                return;
            }

            Console.Write("Телефон (Enter - пропустити): ");
            string vetPhone = Console.ReadLine() ?? "";

            Console.Write("Email (Enter - пропустити): ");
            string vetEmail = Console.ReadLine() ?? "";

            var addResult = _vetManager.Add(vetName, vetSpec, experience, vetPhone, vetEmail);

            if (addResult.Success)
            {
                var newVet = (Veterinarian)addResult.Data;
                Console.WriteLine($"\n✓ Ветеринара додано! ID: {newVet.Id}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void ViewAllVeterinarians()
        {
            Console.Clear();
            Console.WriteLine("═══ ВСІ ВЕТЕРИНАРИ ═══\n");

            var allVets = _vetManager.GetAll();

            if (allVets.Count == 0)
            {
                Console.WriteLine("Ветеринарів не знайдено.");
            }
            else
            {
                foreach (var vet in allVets)
                {
                    Console.WriteLine($" ID: {vet.Id,-3} │ {vet.FullName,-30} ");
                    Console.ResetColor();
                    Console.WriteLine($"  {GetSpecializationName(vet.Specialization)}");
                    Console.WriteLine($"  Досвід: {vet.ExperienceYears} років");
                    Console.WriteLine($"   Візитів: {vet.TotalVisits} | Дохід: {vet.TotalRevenue:F2} грн");
                    Console.WriteLine();
                }
            }

            Console.ReadKey();
        }

        static void ViewVeterinarianStatistics()
        {
            Console.Clear();
            Console.WriteLine("═══ СТАТИСТИКА ВЕТЕРИНАРА ═══\n");
            Console.Write("ID ветеринара: ");

            if (!int.TryParse(Console.ReadLine(), out int vetId))
            {
                Console.ReadKey();
                return;
            }

            var vetStats = _statisticsManager.GetVeterinarianStatistics(vetId);

            if (vetStats.Count == 0)
            {
                Console.WriteLine("Ветеринара не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n═══ {vetStats["VeterinarianName"]} ═══\n");
            Console.WriteLine($"Всього візитів: {vetStats["TotalVisits"]}");
            Console.WriteLine($"Завершено: {vetStats["CompletedVisits"]}");

            if (vetStats.ContainsKey("TotalRevenue"))
            {
                Console.WriteLine($"Загальний дохід: {vetStats["TotalRevenue"]:F2} грн");
                Console.WriteLine($"Середня вартість візиту: {vetStats["AverageVisitCost"]:F2} грн");
            }

            if (vetStats.ContainsKey("AverageDuration"))
            {
                Console.WriteLine($"Середня тривалість: {vetStats["AverageDuration"]:F0} хв");
            }

            Console.ReadKey();
        }

        static void ManagePassports()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══ ВЕТЕРИНАРНІ ПАСПОРТИ ═══\n");
                Console.WriteLine("1. Створити паспорт");
                Console.WriteLine("2. Переглянути паспорт");
                Console.WriteLine("3. Додати вакцинацію");
                Console.WriteLine("4. Додати протипаразитарну обробку");
                Console.WriteLine("5. Додати хронічне захворювання");
                Console.WriteLine("6. Паспорти з простроченими вакцинаціями");
                Console.WriteLine("0. Назад");
                Console.Write("\nОберіть опцію: ");

                string userChoice = Console.ReadLine() ?? "";

                switch (userChoice)
                {
                    case "1": CreatePassport(); break;
                    case "2": ViewPetPassport(); break;
                    case "3": AddVaccination(); break;
                    case "4": AddAntiparasitic(); break;
                    case "5": AddChronicDisease(); break;
                    case "6": ViewOverdueVaccinations(); break;
                    case "0": return;
                }
            }
        }

        static void CreatePassport()
        {
            Console.Clear();
            Console.WriteLine("═══ СТВОРИТИ ПАСПОРТ ═══\n");
            Console.Write("ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.ReadKey();
                return;
            }

            var createResult = _passportManager.Create(petId);

            if (createResult.Success)
            {
                var newPassport = (PetPassport)createResult.Data;
                Console.WriteLine($"\n✓ Паспорт створено!");
                Console.WriteLine($"Номер: {newPassport.PassportNumber}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n✗ {createResult.Data}");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void ViewPetPassport()
        {
            Console.Clear();
            Console.WriteLine("═══ ПАСПОРТ ТВАРИНИ ═══\n");
            Console.Write("ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.ReadKey();
                return;
            }

            var petPassport = _passportManager.GetByPetId(petId);
            if (petPassport == null)
            {
                Console.WriteLine("Паспорт не знайдено!");
                Console.ReadKey();
                return;
            }

            var targetPet = _petManager.GetById(petId);
            Console.WriteLine($"\n═══ {targetPet?.Name} ═══");
            Console.WriteLine($"Номер паспорту: {petPassport.PassportNumber}");
            Console.WriteLine($"Дата видачі: {petPassport.IssueDate:dd.MM.yyyy}");

            Console.WriteLine($"\n ВАКЦИНАЦІЇ ({petPassport.Vaccinations.Count}):");
            foreach (var vacc in petPassport.Vaccinations.OrderByDescending(v => v.Date))
            {
                Console.WriteLine($"  • {vacc.VaccineName} ({GetVaccineTypeName(vacc.VaccineType)})");
                Console.WriteLine($"    Дата: {vacc.Date:dd.MM.yyyy} │ Наступна: {vacc.NextDueDate:dd.MM.yyyy}");
                if (vacc.IsOverdue())
                {
                    Console.WriteLine(" ПРОСТРОЧЕНО!");
                    Console.ResetColor();
                }
            }

            Console.WriteLine($"\n ПРОТИПАРАЗИТАРНІ ОБРОБКИ ({petPassport.AntiParasiticTreatments.Count}):");
            foreach (var treat in petPassport.AntiParasiticTreatments.OrderByDescending(t => t.Date))
            {
                Console.WriteLine($"  • {treat.PreparationName}");
                Console.WriteLine($"    Дата: {treat.Date:dd.MM.yyyy} │ Наступна: {treat.NextDueDate:dd.MM.yyyy}");
            }

            if (petPassport.ChronicDiseases.Count > 0)
            {
                Console.WriteLine($"\n  ХРОНІЧНІ ЗАХВОРЮВАННЯ ({petPassport.ChronicDiseases.Count}):");
                foreach (var disease in petPassport.ChronicDiseases)
                {
                    Console.WriteLine($"  • {GetChronicDiseaseTypeName(disease.Type)}");
                    Console.WriteLine($"    {disease.Description}");
                    if (!string.IsNullOrWhiteSpace(disease.Restrictions))
                        Console.WriteLine($"    Обмеження: {disease.Restrictions}");
                }
            }

            if (!string.IsNullOrWhiteSpace(petPassport.Allergies))
            {
                Console.WriteLine($"\n АЛЕРГІЇ:");
                Console.WriteLine($"  {petPassport.Allergies}");
            }

            if (petPassport.PastSurgeries.Count > 0)
            {
                Console.WriteLine($"\n ОПЕРАЦІЇ ({petPassport.PastSurgeries.Count}):");
                foreach (var surgery in petPassport.PastSurgeries)
                {
                    Console.WriteLine($"  • {surgery}");
                }
            }

            Console.ReadKey();
        }

        static void AddVaccination()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ВАКЦИНАЦІЮ ═══\n");
            Console.Write("ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.ReadKey();
                return;
            }

            var petPassport = _passportManager.GetByPetId(petId);
            if (petPassport == null)
            {
                Console.WriteLine("Паспорт не знайдено! Створіть спочатку паспорт.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nТип вакцини:");
            Console.WriteLine("1. Сказ");
            Console.WriteLine("2. Парвовірус");
            Console.WriteLine("3. Чумка");
            Console.WriteLine("4. Лептоспіроз");
            Console.WriteLine("5. Бордетельоз");
            Console.WriteLine("6. Комплексна");
            Console.Write("Оберіть: ");

            VaccineType vaccType = Console.ReadLine() switch
            {
                "2" => VaccineType.Parvovirus,
                "3" => VaccineType.Distemper,
                "4" => VaccineType.Leptospirosis,
                "5" => VaccineType.Bordetella,
                "6" => VaccineType.Complex,
                _ => VaccineType.Rabies
            };

            Console.Write("\nНазва вакцини: ");
            string vaccName = Console.ReadLine() ?? "";

            Console.Write("Наступна вакцинація через (днів): ");
            if (!int.TryParse(Console.ReadLine(), out int daysUntilNext))
            {
                Console.ReadKey();
                return;
            }

            Console.Write("ID ветеринара: ");
            if (!int.TryParse(Console.ReadLine(), out int vetId))
            {
                Console.ReadKey();
                return;
            }

            DateTime nextDate = DateTime.Now.AddDays(daysUntilNext);
            var addResult = _passportManager.AddVaccination(petPassport.Id, vaccType, vaccName, nextDate, vetId);

            if (addResult.Success)
            {
                Console.WriteLine("\n✓ Вакцинацію додано!");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void AddAntiparasitic()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ПРОТИПАРАЗИТАРНУ ОБРОБКУ ═══\n");
            Console.Write("ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.ReadKey();
                return;
            }

            var petPassport = _passportManager.GetByPetId(petId);
            if (petPassport == null)
            {
                Console.WriteLine("Паспорт не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.Write("\nНазва препарату: ");
            string prepName = Console.ReadLine() ?? "";

            Console.Write("Наступна обробка через (днів): ");
            if (!int.TryParse(Console.ReadLine(), out int daysUntilNext))
            {
                Console.ReadKey();
                return;
            }

            Console.Write("ID ветеринара: ");
            if (!int.TryParse(Console.ReadLine(), out int vetId))
            {
                Console.ReadKey();
                return;
            }

            DateTime nextDate = DateTime.Now.AddDays(daysUntilNext);
            var addResult = _passportManager.AddAntiParasiticTreatment(petPassport.Id, prepName, nextDate, vetId);

            if (addResult.Success)
            {
                Console.WriteLine("\n✓ Обробку додано!");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void AddChronicDisease()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ХРОНІЧНЕ ЗАХВОРЮВАННЯ ═══\n");
            Console.Write("ID тварини: ");

            if (!int.TryParse(Console.ReadLine(), out int petId))
            {
                Console.ReadKey();
                return;
            }

            var petPassport = _passportManager.GetByPetId(petId);
            if (petPassport == null)
            {
                Console.WriteLine("Паспорт не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nТип захворювання:");
            Console.WriteLine("1. Діабет");
            Console.WriteLine("2. Артрит");
            Console.WriteLine("3. Серцева недостатність");
            Console.WriteLine("4. Ниркова недостатність");
            Console.WriteLine("5. Астма");
            Console.WriteLine("6. Епілепсія");
            Console.WriteLine("7. Алергія");
            Console.Write("Оберіть: ");

            ChronicDiseaseType diseaseType = Console.ReadLine() switch
            {
                "2" => ChronicDiseaseType.Arthritis,
                "3" => ChronicDiseaseType.HeartFailure,
                "4" => ChronicDiseaseType.KidneyFailure,
                "5" => ChronicDiseaseType.Asthma,
                "6" => ChronicDiseaseType.Epilepsy,
                "7" => ChronicDiseaseType.Allergy,
                _ => ChronicDiseaseType.Diabetes
            };

            Console.Write("\nОпис: ");
            string diseaseDesc = Console.ReadLine() ?? "";

            Console.Write("Обмеження: ");
            string restrictions = Console.ReadLine() ?? "";

            var addResult = _passportManager.AddChronicDisease(petPassport.Id, diseaseType, diseaseDesc, restrictions);

            if (addResult.Success)
            {
                Console.WriteLine("\n✓ Захворювання додано!");
                Console.ResetColor();
            }

            Console.ReadKey();
        }

        static void ViewOverdueVaccinations()
        {
            Console.Clear();
            Console.WriteLine("═══ ПРОСТРОЧЕНІ ВАКЦИНАЦІЇ ═══\n");

            var overduePassports = _passportManager.GetPassportsWithOverdueVaccinations();

            if (overduePassports.Count == 0)
            {
                Console.WriteLine("✓ Прострочених вакцинацій немає!");
                Console.ResetColor();
            }
            else
            {
                foreach (var passport in overduePassports)
                {
                    var targetPet = _petManager.GetById(passport.PetId);
                    var petOwner = _ownerManager.GetById(targetPet.OwnerId);

                    Console.WriteLine($"  {targetPet?.Name} (Власник: {petOwner?.FullName})");
                    Console.ResetColor();

                    foreach (var vacc in passport.GetOverdueVaccinations())
                    {
                        Console.WriteLine($"  • {vacc.VaccineName}");
                        Console.WriteLine($"    Була: {vacc.Date:dd.MM.yyyy} │ Мала бути: {vacc.NextDueDate:dd.MM.yyyy}");
                        int daysOverdue = (DateTime.Now - vacc.NextDueDate).Days;
                        Console.WriteLine($"    Прострочено на {daysOverdue} днів");
                    }
                    Console.WriteLine();
                }
            }

            Console.ReadKey();
        }

        static void ShowStatistics()
        {
            Console.Clear();
            Console.WriteLine("═══ СТАТИСТИКА КЛІНІКИ ═══\n");
            Console.WriteLine("1. Загальна статистика");
            Console.WriteLine("2. Статистика по кабінетах");
            Console.WriteLine("3. Статистика по процедурах");
            Console.WriteLine("4. ТОП ветеринарів");
            Console.WriteLine("5. Найпопулярніші процедури");
            Console.WriteLine("0. Назад");
            Console.Write("\nОберіть опцію: ");

            string userChoice = Console.ReadLine() ?? "";

            switch (userChoice)
            {
                case "1": ShowGeneralStatistics(); break;
                case "2": ShowCabinetStatistics(); break;
                case "3": ShowProcedureStatistics(); break;
                case "4": ShowTopVeterinarians(); break;
                case "5": ShowTopProcedures(); break;
            }
        }

        static void ShowGeneralStatistics()
        {
            Console.Clear();
            Console.WriteLine("═══ ЗАГАЛЬНА СТАТИСТИКА ═══\n");

            var generalStats = _statisticsManager.GetGeneralStatistics();

            Console.WriteLine($"Всього візитів: {generalStats["TotalVisits"]}");
            Console.WriteLine($"Зареєстровано: {generalStats["RegisteredVisits"]}");
            Console.WriteLine($"В процесі: {generalStats["InProgressVisits"]}");
            Console.WriteLine($"Завершено: {generalStats["CompletedVisits"]}");
            Console.WriteLine($"Скасовано: {generalStats["CancelledVisits"]}");

            if (generalStats.ContainsKey("TotalRevenue"))
            {
                Console.WriteLine($"\nЗагальний дохід: {generalStats["TotalRevenue"]:F2} грн");
                Console.WriteLine($"Середня вартість візиту: {generalStats["AverageVisitCost"]:F2} грн");
                Console.WriteLine($"Середня оплата: {generalStats["AverageActualPayment"]:F2} грн");
            }

            if (generalStats.ContainsKey("AverageVisitDuration"))
            {
                Console.WriteLine($"Середня тривалість візиту: {generalStats["AverageVisitDuration"]:F0} хв");
            }

            Console.ReadKey();
        }

        static void ShowCabinetStatistics()
        {
            Console.Clear();
            Console.WriteLine("═══ СТАТИСТИКА ПО КАБІНЕТАХ ═══\n");
            Console.Write($"Номер кабінету (1-{ClinicConfiguration.MaxCabinets}): ");

            if (!int.TryParse(Console.ReadLine(), out int cabinetNum))
            {
                Console.ReadKey();
                return;
            }

            var cabinetStats = _statisticsManager.GetCabinetStatistics(cabinetNum);

            Console.WriteLine($"\n═══ КАБІНЕТ №{cabinetNum} ═══\n");
            Console.WriteLine($"Всього візитів: {cabinetStats["TotalVisits"]}");
            Console.WriteLine($"Завершено: {cabinetStats["CompletedVisits"]}");

            if (cabinetStats.ContainsKey("AverageDuration"))
            {
                Console.WriteLine($"Середня тривалість: {cabinetStats["AverageDuration"]:F0} хв");
            }

            if (cabinetStats.ContainsKey("TotalRevenue"))
            {
                Console.WriteLine($"Загальний дохід: {cabinetStats["TotalRevenue"]:F2} грн");
            }

            Console.ReadKey();
        }

        static void ShowProcedureStatistics()
        {
            Console.Clear();
            Console.WriteLine("═══ СТАТИСТИКА ПО ПРОЦЕДУРАХ ═══\n");
            Console.Write("ID процедури: ");

            if (!int.TryParse(Console.ReadLine(), out int procId))
            {
                Console.ReadKey();
                return;
            }

            var procStats = _statisticsManager.GetProcedureStatistics(procId);

            if (procStats.Count == 0)
            {
                Console.WriteLine("Процедуру не знайдено!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n═══ {procStats["ProcedureName"]} ═══\n");
            Console.WriteLine($"Виконано разів: {procStats["TimesPerformed"]}");
            Console.WriteLine($"Вартість: {procStats["ProcedureCost"]} грн");
            Console.WriteLine($"Собівартість: {procStats["ProcedureSelfCost"]} грн");
            Console.WriteLine($"Прибуток за процедуру: {procStats["ProfitPerProcedure"]} грн");

            if (procStats.ContainsKey("TotalRevenue"))
            {
                Console.WriteLine($"\nЗагальний дохід: {procStats["TotalRevenue"]:F2} грн");
                Console.WriteLine($"Загальний прибуток: {procStats["TotalProfit"]:F2} грн");
            }

            Console.ReadKey();
        }

        static void ShowTopVeterinarians()
        {
            Console.Clear();
            Console.WriteLine("═══ ТОП ВЕТЕРИНАРІВ ═══\n");

            var topVets = _statisticsManager.GetTopVeterinarians(5);

            int position = 1;
            foreach (var vetData in topVets)
            {
                var targetVet = _vetManager.GetById(vetData.Key);
                if (targetVet != null)
                {
                    Console.ForegroundColor = position switch
                    {
                        1 => ConsoleColor.Yellow,
                        2 => ConsoleColor.Gray,
                        3 => ConsoleColor.DarkYellow,
                        _ => ConsoleColor.White
                    };
                    Console.WriteLine($"{position}. {targetVet.FullName}: {vetData.Value} візитів");
                    Console.ResetColor();
                    position++;
                }
            }

            Console.ReadKey();
        }

        static void ShowTopProcedures()
        {
            Console.Clear();
            Console.WriteLine("═══ НАЙПОПУЛЯРНІШІ ПРОЦЕДУРИ ═══\n");

            var topProcs = _statisticsManager.GetMostPerformedProcedures(5);

            int position = 1;
            foreach (var procData in topProcs)
            {
                var targetProc = _procedureManager.GetById(procData.Key);
                if (targetProc != null)
                {
                    Console.ForegroundColor = position switch
                    {
                        1 => ConsoleColor.Yellow,
                        2 => ConsoleColor.Gray,
                        3 => ConsoleColor.DarkYellow,
                        _ => ConsoleColor.White
                    };
                    Console.WriteLine($"{position}. {targetProc.Name}: {procData.Value} разів");
                    Console.ResetColor();
                    position++;
                }
            }

            Console.ReadKey();
        }

        static void ShowMyVisits()
        {
            Console.Clear();
            Console.WriteLine("═══ МОЇ ВІЗИТИ ═══\n");
            Console.WriteLine("Функція для ветеринара - бачить тільки свої візити");
            Console.ReadKey();
        }

        static void StartVisit()
        {
            Console.Clear();
            Console.WriteLine("═══ ПОЧАТИ ВІЗИТ ═══\n");
            Console.WriteLine("Функція для ветеринара");
            Console.ReadKey();
        }

        static void AddPassportEntry()
        {
            Console.Clear();
            Console.WriteLine("═══ ДОДАТИ ЗАПИС В ПАСПОРТ ═══\n");
            Console.WriteLine("Функція для ветеринара");
            Console.ReadKey();
        }

        static string GetSpecializationName(VeterinarianSpecialization spec)
        {
            return spec switch
            {
                VeterinarianSpecialization.GeneralPractice => "Загальна практика",
                VeterinarianSpecialization.Surgeon => "Хірург",
                VeterinarianSpecialization.Therapist => "Терапевт",
                VeterinarianSpecialization.Dermatologist => "Дерматолог",
                VeterinarianSpecialization.Ophthalmologist => "Офтальмолог",
                VeterinarianSpecialization.Cardiologist => "Кардіолог",
                _ => "Невідомо"
            };
        }

        static string GetProcedureTypeName(ProcedureType type)
        {
            return type switch
            {
                ProcedureType.Diagnostics => "Діагностика",
                ProcedureType.Vaccination => "Вакцинація",
                ProcedureType.Surgery => "Хірургія",
                ProcedureType.Therapy => "Терапія",
                ProcedureType.Prevention => "Профілактика",
                ProcedureType.AntiParasitic => "Протипаразитарна",
                _ => "Невідомо"
            };
        }

        static string GetVisitStatusName(VisitStatus status)
        {
            return status switch
            {
                VisitStatus.Registered => "Зареєстрований",
                VisitStatus.InProgress => "В процесі",
                VisitStatus.Completed => "Завершено",
                VisitStatus.Cancelled => "Скасовано",
                _ => "Невідомо"
            };
        }

        static ConsoleColor GetVisitStatusColor(VisitStatus status)
        {
            return status switch
            {
                VisitStatus.Registered => ConsoleColor.Yellow,
                VisitStatus.InProgress => ConsoleColor.Cyan,
                VisitStatus.Completed => ConsoleColor.Green,
                VisitStatus.Cancelled => ConsoleColor.Red,
                _ => ConsoleColor.White
            };
        }

        static string GetVaccineTypeName(VaccineType type)
        {
            return type switch
            {
                VaccineType.Rabies => "Сказ",
                VaccineType.Parvovirus => "Парвовірус",
                VaccineType.Distemper => "Чумка",
                VaccineType.Leptospirosis => "Лептоспіроз",
                VaccineType.Bordetella => "Бордетельоз",
                VaccineType.Complex => "Комплексна",
                _ => "Невідомо"
            };
        }

        static string GetChronicDiseaseTypeName(ChronicDiseaseType type)
        {
            return type switch
            {
                ChronicDiseaseType.Diabetes => "Діабет",
                ChronicDiseaseType.Arthritis => "Артрит",
                ChronicDiseaseType.HeartFailure => "Серцева недостатність",
                ChronicDiseaseType.KidneyFailure => "Ниркова недостатність",
                ChronicDiseaseType.Asthma => "Астма",
                ChronicDiseaseType.Epilepsy => "Епілепсія",
                ChronicDiseaseType.Allergy => "Алергія",
                _ => "Невідомо"
            };
        }
    }
}