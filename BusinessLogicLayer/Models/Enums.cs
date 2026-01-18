using System;

namespace BusinessLogicLayer.Models
{
    /// <summary>Стать тварини</summary>
    public enum PetGender
    {
        /// <summary>Самець</summary>
        Male,
        /// <summary>Самка</summary>
        Female
    }

    /// <summary>Статус візиту</summary>
    public enum VisitStatus
    {
        /// <summary>Зареєстрований</summary>
        Registered,
        /// <summary>В процесі</summary>
        InProgress,
        /// <summary>Завершено</summary>
        Completed,
        /// <summary>Скасовано</summary>
        Cancelled
    }

    /// <summary>Тип процедури</summary>
    public enum ProcedureType
    {
        /// <summary>Діагностика</summary>
        Diagnostics,
        /// <summary>Вакцинація</summary>
        Vaccination,
        /// <summary>Хірургія</summary>
        Surgery,
        /// <summary>Терапія</summary>
        Therapy,
        /// <summary>Профілактика</summary>
        Prevention,
        /// <summary>Протипаразитарна обробка</summary>
        AntiParasitic
    }

    /// <summary>Спеціалізація ветеринара</summary>
    public enum VeterinarianSpecialization
    {
        /// <summary>Загальна практика</summary>
        GeneralPractice,
        /// <summary>Хірург</summary>
        Surgeon,
        /// <summary>Терапевт</summary>
        Therapist,
        /// <summary>Дерматолог</summary>
        Dermatologist,
        /// <summary>Офтальмолог</summary>
        Ophthalmologist,
        /// <summary>Кардіолог</summary>
        Cardiologist
    }

    /// <summary>Тип вакцини</summary>
    public enum VaccineType
    {
        /// <summary>Сказ</summary>
        Rabies,
        /// <summary>Парвовірус</summary>
        Parvovirus,
        /// <summary>Чумка</summary>
        Distemper,
        /// <summary>Лептоспіроз</summary>
        Leptospirosis,
        /// <summary>Бордетельоз</summary>
        Bordetella,
        /// <summary>Комплексна</summary>
        Complex
    }

    /// <summary>Тип хронічного захворювання</summary>
    public enum ChronicDiseaseType
    {
        /// <summary>Діабет</summary>
        Diabetes,
        /// <summary>Артрит</summary>
        Arthritis,
        /// <summary>Серцева недостатність</summary>
        HeartFailure,
        /// <summary>Ниркова недостатність</summary>
        KidneyFailure,
        /// <summary>Астма</summary>
        Asthma,
        /// <summary>Епілепсія</summary>
        Epilepsy,
        /// <summary>Алергія</summary>
        Allergy
    }
}