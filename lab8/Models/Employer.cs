using System;

namespace lab8.Models
{
    public class Employer
    {
        public Guid Id { get; private set; }
        public string CompanyName { get; set; }
        public string ContactEmail { get; set; }

        public Employer(string companyName, string contactEmail)
        {
            Id = Guid.NewGuid();
            CompanyName = companyName;
            ContactEmail = contactEmail;
        }

        public void Update(string companyName, string contactEmail)
        {
            CompanyName = companyName;
            ContactEmail = contactEmail;
        }

        public void Display()
        {
            Console.WriteLine($"[Роботодавець] {CompanyName} | Контакт: {ContactEmail}");
        }
    }
}
