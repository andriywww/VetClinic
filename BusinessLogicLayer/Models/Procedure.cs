namespace BusinessLogicLayer.Models
{
    public class Procedure
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ProcedureType Type { get; set; }
        public decimal Cost { get; set; }
        public decimal SelfCost { get; set; }
        public int DurationMinutes { get; set; }
        public string Description { get; set; }
        public bool IsBlocked { get; set; }
        public string BlockReason { get; set; }

        public Procedure() { }

        public Procedure(string name, ProcedureType type, decimal cost, decimal selfCost, int durationMinutes)
        {
            Name = name;
            Type = type;
            Cost = cost;
            SelfCost = selfCost;
            DurationMinutes = durationMinutes;
            IsBlocked = false;
        }

        public decimal GetProfit()
        {
            return Cost - SelfCost;
        }

        public void Block(string reason)
        {
            IsBlocked = true;
            BlockReason = reason;
        }

        public void Unblock()
        {
            IsBlocked = false;
            BlockReason = null;
        }
    }
}