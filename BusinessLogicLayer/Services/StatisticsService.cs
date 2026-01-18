using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLogicLayer.Models;

namespace BusinessLogicLayer.Services
{
    public class StatisticsService
    {
        private VisitService _visitManager;
        private VeterinarianService _vetManager;
        private ProcedureService _procedureManager;
        private CalculationService _calculationManager;

        public StatisticsService(VisitService visitManager, VeterinarianService vetManager,
            ProcedureService procedureManager, CalculationService calculationManager)
        {
            _visitManager = visitManager;
            _vetManager = vetManager;
            _procedureManager = procedureManager;
            _calculationManager = calculationManager;
        }

        public Dictionary<string, object> GetGeneralStatistics(DateTime? startDate = null, DateTime? endDate = null)
        {
            var allVisits = _visitManager.GetAll().AsEnumerable();

            if (startDate.HasValue)
                allVisits = allVisits.Where(v => v.VisitDate >= startDate.Value);
            if (endDate.HasValue)
                allVisits = allVisits.Where(v => v.VisitDate <= endDate.Value);

            var visitsList = allVisits.ToList();

            var statsData = new Dictionary<string, object>
            {
                ["TotalVisits"] = visitsList.Count,
                ["RegisteredVisits"] = visitsList.Count(v => v.Status == VisitStatus.Registered),
                ["InProgressVisits"] = visitsList.Count(v => v.Status == VisitStatus.InProgress),
                ["CompletedVisits"] = visitsList.Count(v => v.Status == VisitStatus.Completed),
                ["CancelledVisits"] = visitsList.Count(v => v.Status == VisitStatus.Cancelled)
            };

            var completedVisits = visitsList.Where(v => v.Status == VisitStatus.Completed).ToList();
            if (completedVisits.Any())
            {
                statsData["TotalRevenue"] = completedVisits.Sum(v => v.ActualPayment);
                statsData["AverageVisitCost"] = completedVisits.Average(v => v.TotalCost);
                statsData["AverageActualPayment"] = completedVisits.Average(v => v.ActualPayment);

                var visitsWithDuration = completedVisits.Where(v => v.GetDuration().TotalMinutes > 0).ToList();
                if (visitsWithDuration.Any())
                {
                    statsData["AverageVisitDuration"] = visitsWithDuration.Average(v => v.GetDuration().TotalMinutes);
                }
            }

            return statsData;
        }

        public Dictionary<string, object> GetCabinetStatistics(int cabinetNum, DateTime? startDate = null, DateTime? endDate = null)
        {
            var cabinetVisits = _visitManager.GetAll().Where(v => v.CabinetNumber == cabinetNum).AsEnumerable();

            if (startDate.HasValue)
                cabinetVisits = cabinetVisits.Where(v => v.VisitDate >= startDate.Value);
            if (endDate.HasValue)
                cabinetVisits = cabinetVisits.Where(v => v.VisitDate <= endDate.Value);

            var visitsList = cabinetVisits.ToList();

            var statsData = new Dictionary<string, object>
            {
                ["CabinetNumber"] = cabinetNum,
                ["TotalVisits"] = visitsList.Count,
                ["CompletedVisits"] = visitsList.Count(v => v.Status == VisitStatus.Completed)
            };

            var completedVisits = visitsList.Where(v => v.Status == VisitStatus.Completed && v.GetDuration().TotalMinutes > 0).ToList();
            if (completedVisits.Any())
            {
                statsData["AverageDuration"] = completedVisits.Average(v => v.GetDuration().TotalMinutes);
                statsData["TotalRevenue"] = completedVisits.Sum(v => v.ActualPayment);
            }

            return statsData;
        }

        public Dictionary<string, object> GetVeterinarianStatistics(int vetId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var targetVet = _vetManager.GetById(vetId);
            if (targetVet == null)
                return new Dictionary<string, object>();

            var vetVisits = _visitManager.GetByVeterinarianId(vetId).AsEnumerable();

            if (startDate.HasValue)
                vetVisits = vetVisits.Where(v => v.VisitDate >= startDate.Value);
            if (endDate.HasValue)
                vetVisits = vetVisits.Where(v => v.VisitDate <= endDate.Value);

            var visitsList = vetVisits.ToList();

            var statsData = new Dictionary<string, object>
            {
                ["VeterinarianName"] = targetVet.FullName,
                ["TotalVisits"] = visitsList.Count,
                ["CompletedVisits"] = visitsList.Count(v => v.Status == VisitStatus.Completed)
            };

            var completedVisits = visitsList.Where(v => v.Status == VisitStatus.Completed).ToList();
            if (completedVisits.Any())
            {
                statsData["TotalRevenue"] = completedVisits.Sum(v => v.ActualPayment);
                statsData["AverageVisitCost"] = completedVisits.Average(v => v.TotalCost);

                var visitsWithDuration = completedVisits.Where(v => v.GetDuration().TotalMinutes > 0).ToList();
                if (visitsWithDuration.Any())
                {
                    statsData["AverageDuration"] = visitsWithDuration.Average(v => v.GetDuration().TotalMinutes);
                }
            }

            return statsData;
        }

        public Dictionary<string, object> GetProcedureStatistics(int procId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var targetProc = _procedureManager.GetById(procId);
            if (targetProc == null)
                return new Dictionary<string, object>();

            var allVisits = _visitManager.GetAll().AsEnumerable();

            if (startDate.HasValue)
                allVisits = allVisits.Where(v => v.VisitDate >= startDate.Value);
            if (endDate.HasValue)
                allVisits = allVisits.Where(v => v.VisitDate <= endDate.Value);

            var visitsWithProc = allVisits.Where(v => v.ProcedureIds.Contains(procId)).ToList();

            var statsData = new Dictionary<string, object>
            {
                ["ProcedureName"] = targetProc.Name,
                ["TimesPerformed"] = visitsWithProc.Count,
                ["ProcedureCost"] = targetProc.Cost,
                ["ProcedureSelfCost"] = targetProc.SelfCost,
                ["ProfitPerProcedure"] = targetProc.GetProfit()
            };

            if (visitsWithProc.Any())
            {
                statsData["TotalRevenue"] = visitsWithProc.Count * targetProc.Cost;
                statsData["TotalProfit"] = visitsWithProc.Count * targetProc.GetProfit();
            }

            return statsData;
        }

        public List<KeyValuePair<int, int>> GetTopVeterinarians(int topCount = 5)
        {
            var allVets = _vetManager.GetAll();
            return allVets
                .OrderByDescending(v => v.TotalVisits)
                .Take(topCount)
                .Select(v => new KeyValuePair<int, int>(v.Id, v.TotalVisits))
                .ToList();
        }

        public List<KeyValuePair<int, int>> GetMostPerformedProcedures(int topCount = 5)
        {
            var allVisits = _visitManager.GetAll();
            var procedureUsage = new Dictionary<int, int>();

            foreach (var visit in allVisits)
            {
                foreach (var procId in visit.ProcedureIds)
                {
                    if (procedureUsage.ContainsKey(procId))
                        procedureUsage[procId]++;
                    else
                        procedureUsage[procId] = 1;
                }
            }

            return procedureUsage
                .OrderByDescending(kv => kv.Value)
                .Take(topCount)
                .ToList();
        }
    }
}