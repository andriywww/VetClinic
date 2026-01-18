using System;

namespace BusinessLogicLayer.Models
{
    public class Owner
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime RegistrationDate { get; set; }

        public Owner()
        {
            RegistrationDate = DateTime.Now;
        }

        public Owner(string fullName, string phone, string email, string address)
        {
            FullName = fullName;
            Phone = phone;
            Email = email;
            Address = address;
            RegistrationDate = DateTime.Now;
        }
    }
}