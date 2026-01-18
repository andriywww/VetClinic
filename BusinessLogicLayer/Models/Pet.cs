using System;

namespace BusinessLogicLayer.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public PetGender Gender { get; set; }
        public int OwnerId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public double Weight { get; set; }
        public string Color { get; set; }
        public string SpecialMarks { get; set; }

        public Pet()
        {
            RegistrationDate = DateTime.Now;
        }

        public Pet(string name, string species, string breed, int age, PetGender gender, int ownerId)
        {
            Name = name;
            Species = species;
            Breed = breed;
            Age = age;
            Gender = gender;
            OwnerId = ownerId;
            RegistrationDate = DateTime.Now;
        }
    }
}