using BusinessLogicLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Services
{
    public class ProcedureService
    {
        private List<Procedure> _proceduresList;
        private int _nextProcedureId = 1;

        public ProcedureService()
        {
            _proceduresList = new List<Procedure>();
        }

        public List<Procedure> GetAll() => _proceduresList;

        public Procedure GetById(int procedureId) => _proceduresList.FirstOrDefault(p => p.Id == procedureId);

        public List<Procedure> GetByType(ProcedureType procType) =>
            _proceduresList.Where(p => p.Type == procType).ToList();

        public List<Procedure> GetAvailable() => _proceduresList.Where(p => !p.IsBlocked).ToList();

        public OperationResult Add(string procedureName, ProcedureType procType, decimal cost,
            decimal selfCost, int durationMins, string description = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(procedureName))
                    return OperationResult.Fail("Назва процедури не може бути порожньою");

                if (cost < 0)
                    return OperationResult.Fail("Вартість не може бути від'ємною");

                if (selfCost < 0)
                    return OperationResult.Fail("Собівартість не може бути від'ємною");

                if (durationMins <= 0)
                    return OperationResult.Fail("Тривалість має бути більше 0");

                var newProcedure = new Procedure(procedureName, procType, cost, selfCost, durationMins)
                {
                    Id = _nextProcedureId++,
                    Description = description
                };

                _proceduresList.Add(newProcedure);
                return OperationResult.Ok(newProcedure);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Update(Procedure updatedProc)
        {
            try
            {
                if (updatedProc == null)
                    return OperationResult.Fail("Процедура не може бути null");

                var existingProc = GetById(updatedProc.Id);
                if (existingProc == null)
                    return OperationResult.Fail("Процедуру не знайдено");

                existingProc.Name = updatedProc.Name;
                existingProc.Type = updatedProc.Type;
                existingProc.Cost = updatedProc.Cost;
                existingProc.SelfCost = updatedProc.SelfCost;
                existingProc.DurationMinutes = updatedProc.DurationMinutes;
                existingProc.Description = updatedProc.Description;

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult Delete(int procedureId)
        {
            try
            {
                var procToRemove = GetById(procedureId);
                if (procToRemove == null)
                    return OperationResult.Fail("Процедуру не знайдено");

                _proceduresList.Remove(procToRemove);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult BlockProcedure(int procedureId, string blockReason)
        {
            try
            {
                var procedureToBlock = GetById(procedureId);
                if (procedureToBlock == null)
                    return OperationResult.Fail("Процедуру не знайдено");

                procedureToBlock.Block(blockReason);
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public OperationResult UnblockProcedure(int procedureId)
        {
            try
            {
                var procedureToUnblock = GetById(procedureId);
                if (procedureToUnblock == null)
                    return OperationResult.Fail("Процедуру не знайдено");

                procedureToUnblock.Unblock();
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail($"Помилка: {ex.Message}");
            }
        }

        public void LoadProcedures(List<Procedure> proceduresData)
        {
            _proceduresList = proceduresData ?? new List<Procedure>();
            _nextProcedureId = _proceduresList.Any() ? _proceduresList.Max(p => p.Id) + 1 : 1;
        }
    }
}