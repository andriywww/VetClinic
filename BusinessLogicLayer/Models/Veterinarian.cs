using System;

namespace BusinessLogicLayer.Models
{
    public class Veterinarian
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public VeterinarianSpecialization Specialization { get; set; }
        public int ExperienceYears { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime HireDate { get; set; }
        public int TotalVisits { get; set; }
        public decimal TotalRevenue { get; set; }

        public Veterinarian()
        {
            HireDate = DateTime.Now;
        }

        public Veterinarian(string fullName, VeterinarianSpecialization specialization, int experienceYears)
        {
            FullName = fullName;
            Specialization = specialization;
            ExperienceYears = experienceYears;
            HireDate = DateTime.Now;
            TotalVisits = 0;
            TotalRevenue = 0m;
        }

        public void IncrementVisit()
        {
            TotalVisits++;
        }

        public void AddRevenue(decimal amount)
        {
            TotalRevenue += amount;
        }
    }
}