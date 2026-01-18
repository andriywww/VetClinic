using System;

namespace BusinessLogicLayer.Models
{
    public static class ClinicConfiguration
    {
        public const string ClinicName = "VetCare+ Ветеринарна Клініка";
        public const string ClinicAddress = "вул. Зоологічна, 15, Київ";
        public const string ClinicPhone = "+380 44 123 4567";

        public const int WorkingHoursStart = 8;
        public const int WorkingHoursEnd = 20;

        public const int MaxCabinets = 10;

        public const decimal VaccinationBaseCost = 350m;
        public const decimal SurgeryBaseCost = 1500m;
        public const decimal DiagnosticsBaseCost = 450m;
        public const decimal TherapyBaseCost = 600m;
        public const decimal PreventionBaseCost = 250m;
        public const decimal AntiParasiticBaseCost = 200m;

        public const double AverageVisitDurationMinutes = 45;

        public const int PassportValidityYears = 10;
    }
}