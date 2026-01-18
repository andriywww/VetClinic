using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Models
{
    public class StatusChange
    {
        public int Id { get; set; }
        public VisitStatus Status { get; set; }
        public DateTime Timestamp { get; set; }
        public string Note { get; set; }

        public StatusChange() { }

        public StatusChange(VisitStatus status, string note = "")
        {
            Status = status;
            Timestamp = DateTime.Now;
            Note = note;
        }
    }
    public class Visit
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public int VeterinarianId { get; set; }
        public DateTime VisitDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public VisitStatus Status { get; set; }
        public int CabinetNumber { get; set; }
        public List<int> ProcedureIds { get; set; }
        public List<StatusChange> StatusHistory { get; set; }
        public string Diagnosis { get; set; }
        public string Recommendations { get; set; }
        public decimal TotalCost { get; set; }
        public decimal ActualPayment { get; set; }

        public Visit()
        {
            ProcedureIds = new List<int>();
            StatusHistory = new List<StatusChange>();
            VisitDate = DateTime.Now;
            Status = VisitStatus.Registered;
            AddStatusChange(VisitStatus.Registered);
        }

        public Visit(int petId, int veterinarianId, int cabinetNumber)
        {
            PetId = petId;
            VeterinarianId = veterinarianId;
            CabinetNumber = cabinetNumber;
            ProcedureIds = new List<int>();
            StatusHistory = new List<StatusChange>();
            VisitDate = DateTime.Now;
            Status = VisitStatus.Registered;
            AddStatusChange(VisitStatus.Registered);
        }

        public void AddProcedure(int procedureId)
        {
            if (!ProcedureIds.Contains(procedureId))
            {
                ProcedureIds.Add(procedureId);
            }
        }

        public void AddStatusChange(VisitStatus status, string note = "")
        {
            Status = status;
            StatusHistory.Add(new StatusChange(status, note));

            if (status == VisitStatus.Completed)
            {
                CompletedDate = DateTime.Now;
            }
        }

        public TimeSpan GetDuration()
        {
            if (CompletedDate.HasValue)
            {
                return CompletedDate.Value - VisitDate;
            }
            return TimeSpan.Zero;
        }

        public bool IsCompleted()
        {
            return Status == VisitStatus.Completed;
        }
    }
}