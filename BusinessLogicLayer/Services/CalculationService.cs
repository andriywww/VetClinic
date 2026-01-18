using System;
using System.Linq;
using BusinessLogicLayer.Models;
using BusinessLogicLayer.Services;

namespace BusinessLogicLayer.Services
{
    public class CalculationService
    {
        private ProcedureService _procedureManager;

        public CalculationService(ProcedureService procedureManager)
        {
            _procedureManager = procedureManager;
        }

        public decimal CalculateVisitCost(Visit targetVisit)
        {
            try
            {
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
            catch
            {
                return 0;
            }
        }

        public decimal CalculateVisitProfit(Visit targetVisit)
        {
            try
            {
                if (targetVisit == null) return 0;

                decimal totalProfit = 0;
                foreach (var procId in targetVisit.ProcedureIds)
                {
                    var procedure = _procedureManager.GetById(procId);
                    if (procedure != null)
                    {
                        totalProfit += procedure.GetProfit();
                    }
                }
                return totalProfit;
            }
            catch
            {
                return 0;
            }
        }

        public int CalculateVisitDuration(Visit targetVisit)
        {
            try
            {
                if (targetVisit == null) return 0;

                int totalMinutes = 0;
                foreach (var procId in targetVisit.ProcedureIds)
                {
                    var procedure = _procedureManager.GetById(procId);
                    if (procedure != null)
                    {
                        totalMinutes += procedure.DurationMinutes;
                    }
                }
                return totalMinutes;
            }
            catch
            {
                return 0;
            }
        }

        public decimal CalculateProcedureProfit(Procedure targetProcedure)
        {
            try
            {
                if (targetProcedure == null) return 0;
                return targetProcedure.GetProfit();
            }
            catch
            {
                return 0;
            }
        }

        public double CalculateProfitMargin(Procedure targetProcedure)
        {
            try
            {
                if (targetProcedure == null || targetProcedure.Cost == 0) return 0;
                return (double)((targetProcedure.Cost - targetProcedure.SelfCost) / targetProcedure.Cost * 100);
            }
            catch
            {
                return 0;
            }
        }
    }
}