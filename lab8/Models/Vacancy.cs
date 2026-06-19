using System;

namespace lab8.Models
{
    public class Vacancy
    {
        public Guid Id { get; private set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Description { get; set; }
        public decimal Salary { get; set; }
        
        // Association
        public Employer Company { get; set; }

        public Vacancy(string title, string description, decimal salary, Employer company) 
        {
            Id = Guid.NewGuid();
            Title = title;
            CreatedAt = DateTime.Now;
            Description = description;
            Salary = salary;
            Company = company;
        }

        public void Update(string title, string description, decimal salary, Employer company)
        {
            Title = title;
            Description = description;
            Salary = salary;
            Company = company;
        }

        public void Display()
        {
            Console.WriteLine($"[Вакансія] {Title} | Зарплата: {Salary:C} | Роботодавець: {Company?.CompanyName ?? "Немає"}");
            Console.WriteLine($"  Опис: {Description}");
            Console.WriteLine($"  Дата створення: {CreatedAt.ToShortDateString()}");
        }
    }
}
