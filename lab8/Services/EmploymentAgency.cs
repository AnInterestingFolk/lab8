using System;
using System.Collections.Generic;
using System.Linq;
using lab8.Models;

namespace lab8.Services
{
    public class EmploymentAgency
    {
        // Aggregation 
        // The agency aggregates people, employers, and vacancies
        private List<Unemployed> _unemployedList;
        private List<Employer> _employers;
        private List<Vacancy> _vacancies;

        public EmploymentAgency()
        {
            _unemployedList = new List<Unemployed>();
            _employers = new List<Employer>();
            _vacancies = new List<Vacancy>();
        }

        // --- Unemployed Management ---
        public void AddUnemployed(Unemployed unemployed) => _unemployedList.Add(unemployed);
        public void RemoveUnemployed(Guid id) => _unemployedList.RemoveAll(u => u.Id == id);
        public Unemployed GetUnemployedById(Guid id) => _unemployedList.FirstOrDefault(u => u.Id == id);
        public List<Unemployed> GetUnemployed() => _unemployedList;
        
        public void PrintAllUnemployedSortedByName()
        {
            var sorted = _unemployedList.OrderBy(u => u.FirstName).ToList();
            Console.WriteLine("\n--- Безробітні (Відсортовано за ім'ям) ---");
            foreach (var u in sorted) u.Display();
        }

        public void PrintAllUnemployedSortedBySurname()
        {
            var sorted = _unemployedList.OrderBy(u => u.LastName).ToList();
            Console.WriteLine("\n--- Безробітні (Відсортовано за прізвищем) ---");
            foreach (var u in sorted) u.Display();
        }

        // --- Employer Management ---
        public void AddEmployer(Employer employer) => _employers.Add(employer);
        public void RemoveEmployer(Guid id) => _employers.RemoveAll(e => e.Id == id);
        public Employer GetEmployerById(Guid id) => _employers.FirstOrDefault(e => e.Id == id);
        public List<Employer> GetEmployers() => _employers;

        public void PrintAllEmployersSortedByName()
        {
            var sorted = _employers.OrderBy(e => e.CompanyName).ToList();
            Console.WriteLine("\n--- Роботодавці (Відсортовано за назвою) ---");
            foreach (var e in sorted) e.Display();
        }

        public void PrintAllEmployersSortedByContactEmail() // As proxy for "surname" requirement on firms
        {
            var sorted = _employers.OrderBy(e => e.ContactEmail).ToList();
            Console.WriteLine("\n--- Роботодавці (Відсортовано за контактом) ---");
            foreach (var e in sorted) e.Display();
        }

        // --- Vacancy Management ---
        public void AddVacancy(Vacancy vacancy) => _vacancies.Add(vacancy);
        public void RemoveVacancy(Guid id) => _vacancies.RemoveAll(v => v.Id == id);
        public Vacancy GetVacancyById(Guid id) => _vacancies.FirstOrDefault(v => v.Id == id);
        public List<Vacancy> GetVacancies() => _vacancies;

        public void PrintAllVacanciesSortedBySalary()
        {
            var sorted = _vacancies.OrderByDescending(v => v.Salary).ToList();
            Console.WriteLine("\n--- Вакансії (Відсортовано за зарплатою за спаданням) ---");
            foreach (var v in sorted) v.Display();
        }

        public void PrintAllResumesSortedByTitle()
        {
            var sorted = _unemployedList.Select(u => u.PersonalResume).OrderBy(r => r.Title).ToList();
            Console.WriteLine("\n--- Всі резюме (Відсортовано за заголовком) ---");
            foreach (var r in sorted) r.Display();
        }
    }
}
