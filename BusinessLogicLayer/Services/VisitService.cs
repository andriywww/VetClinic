using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
    public class VisitService
    {
        private List<Visit> _visitsList;
        private int _nextVisitId = 1;
        private PetService _petManager;
        private VeterinarianService _vetManager;
        private ProcedureService _procedureManager;

        public VisitService(PetService petManager, VeterinarianService vetManager, ProcedureService procedureManager)
        {
            _visitsList = new List<Visit>();
            _petManager = petManager;
            _vetManager = vetManager;
            _procedureManager = procedureManager;
        }

        public List<Visit> GetAll() => _visitsList;

        public Visit GetById(int visitId) => _visitsList.FirstOrDefault(v => v.Id == visitId);

        public List<Visit> GetByPetId(int petId) => _visitsList.Where(v => v.PetId == petId).ToList();

        public List<Visit> GetByVeterinarianId(int vetId) => _visitsList.Where(v => v.VeterinarianId == vetId).ToList();

        public List<Visit> GetByStatus(VisitStatus status) => _visitsList.Where(v => v.Status == status).ToList();

        public List<Visit> GetByDate(DateTime targetDate) =>
            _visitsList.Where(v => v.VisitDate.Date == targetDate.Date).ToList();

        public OperationResult Create(int petId, int vetId, int cabinetNum)
        {
            try
            {
                if (cabinetNum < 1 || cabinetNum > ClinicConfiguration.MaxCabinets)
                    return OperationResult.Fail($"Номер кабінету має бути від 1 до {ClinicConfiguration.MaxCabinets}");

                var targetPet = _petManager.GetById(petId);
                if (targetPet == null)
                    return OperationResult.Fail("Тварину не знайдено");

                var targetVet = _vetManager.GetById(vetId);
                if (targetVet == null)
                    return OperationResult.Fail("Ветеринара не знайдено");

                var newVisit = new Visit(petId, vetId, cabinetNum)
                {
                    Id = _nextVisitId++
                };

                _visitsList.Add(newVisit);
                return OperationResult.Ok(newVisit);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult AddProcedureToVisit(int visitId, int procedureId)
        {
            try
            {
                var targetVisit = GetById(visitId);
                if (targetVisit == null)
                    return OperationResult.Fail("Візит не знайдено");

                if (targetVisit.Status == VisitStatus.Completed || targetVisit.Status == VisitStatus.Cancelled)
                    return OperationResult.Fail("Неможливо додати процедуру до завершеного або скасованого візиту");

                var targetProcedure = _procedureManager.GetById(procedureId);
                if (targetProcedure == null)
                    return OperationResult.Fail("Процедуру не знайдено");

                if (targetProcedure.IsBlocked)
                    return OperationResult.Fail($"Процедура заблокована: {targetProcedure.BlockReason}");

                targetVisit.AddProcedure(procedureId);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult ChangeStatus(int visitId, VisitStatus newStatus, string statusNote = "")
        {
            try
            {
                var targetVisit = GetById(visitId);
                if (targetVisit == null)
                    return OperationResult.Fail("Візит не знайдено");

                targetVisit.AddStatusChange(newStatus, statusNote);

                if (newStatus == VisitStatus.Completed)
                {
                    var targetVet = _vetManager.GetById(targetVisit.VeterinarianId);
                    if (targetVet != null)
                    {
                        targetVet.IncrementVisit();
                        targetVet.AddRevenue(targetVisit.TotalCost);
                    }
                }

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult CompleteVisit(int visitId, string diagnosis, string recommendations, decimal actualPayment)
        {
            try
            {
                var targetVisit = GetById(visitId);
                if (targetVisit == null)
                    return OperationResult.Fail("Візит не знайдено");

                if (targetVisit.Status == VisitStatus.Completed)
                    return OperationResult.Fail("Візит вже завершено");

                if (targetVisit.ProcedureIds.Count == 0)
                    return OperationResult.Fail("Не можна завершити візит без процедур");

                decimal totalAmount = 0;
                foreach (var procId in targetVisit.ProcedureIds)
                {
                    var procedure = _procedureManager.GetById(procId);
                    if (procedure != null)
                    {
                        totalAmount += procedure.Cost;
                    }
                }

                targetVisit.TotalCost = totalAmount;
                targetVisit.ActualPayment = actualPayment;
                targetVisit.Diagnosis = diagnosis;
                targetVisit.Recommendations = recommendations;
                targetVisit.AddStatusChange(VisitStatus.Completed);

                var targetVet = _vetManager.GetById(targetVisit.VeterinarianId);
                if (targetVet != null)
                {
                    targetVet.IncrementVisit();
                    targetVet.AddRevenue(actualPayment);
                }

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult CancelVisit(int visitId, string cancellationReason)
        {
            try
            {
                var targetVisit = GetById(visitId);
                if (targetVisit == null)
                    return OperationResult.Fail("Візит не знайдено");

                if (targetVisit.Status == VisitStatus.Completed)
                    return OperationResult.Fail("Неможливо скасувати завершений візит");

                targetVisit.AddStatusChange(VisitStatus.Cancelled, cancellationReason);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public decimal CalculateTotalCost(int visitId)
        {
            var targetVisit = GetById(visitId);
            if (targetVisit == null) return 0;

            decimal totalAmount = 0;
            foreach (var procId in targetVisit.ProcedureIds)
            {
                var procedure = _procedureManager.GetById(procId);
                if (procedure != null)
                {
                    totalAmount += procedure.Cost;
                }
            }
            return totalAmount;
        }

        public void LoadVisits(List<Visit> visitsData)
        {
            _visitsList = visitsData ?? new List<Visit>();
            _nextVisitId = _visitsList.Any() ? _visitsList.Max(v => v.Id) + 1 : 1;
        }
    }
}