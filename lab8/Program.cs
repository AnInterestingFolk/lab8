using System;
using System.Linq;
using lab8.Models;
using lab8.Services;

namespace lab8
{
    internal class Program
    {
        static EmploymentAgency agency = new EmploymentAgency();
        static SearchService searchService = new SearchService();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SeedData();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ БІРЖІ ПРАЦІ ===");
                Console.WriteLine("1. Керування роботодавцями (Фірмами замовниками)");
                Console.WriteLine("2. Керування вакансіями та резюме");
                Console.WriteLine("3. Керування безробітними");
                Console.WriteLine("4. Пошук");
                Console.WriteLine("5. Вихід");
                Console.Write("Оберіть опцію: ");

                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ManageEmployers(); break;
                    case "2": ManageVacancies(); break;
                    case "3": ManageUnemployed(); break;
                    case "4": SearchMenu(); break;
                    case "5": exit = true; break;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
            }
        }

        static void ManageEmployers()
        {
            Console.WriteLine("\n--- КЕРУВАННЯ РОБОТОДАВЦЯМИ ---");
            Console.WriteLine("1. Додати роботодавця");
            Console.WriteLine("2. Видалити роботодавця");
            Console.WriteLine("3. Змінити дані роботодавця");
            Console.WriteLine("4. Переглянути конкретного роботодавця");
            Console.WriteLine("5. Переглянути всіх (сортування за назвою - 3.5.1)");
            Console.WriteLine("6. Переглянути всіх (сортування за контактом (замість прізвища) - 3.5.2)");
            Console.Write("Оберіть опцію: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Назва компанії: "); var name = Console.ReadLine();
                    Console.Write("Email: "); var email = Console.ReadLine();
                    agency.AddEmployer(new Employer(name, email));
                    Console.WriteLine("Додано успішно.");
                    break;
                case "2":
                    var eToDel = SelectItem(agency.GetEmployers(), e => e.CompanyName);
                    if (eToDel != null) { agency.RemoveEmployer(eToDel.Id); Console.WriteLine("Видалено."); }
                    break;
                case "3":
                    var eToUpdate = SelectItem(agency.GetEmployers(), e => e.CompanyName);
                    if (eToUpdate != null)
                    {
                        Console.Write("Нова назва: "); var nName = Console.ReadLine();
                        Console.Write("Новий Email: "); var nEmail = Console.ReadLine();
                        eToUpdate.Update(nName, nEmail);
                        Console.WriteLine("Оновлено.");
                    }
                    break;
                case "4":
                    SelectItem(agency.GetEmployers(), e => e.CompanyName)?.Display();
                    break;
                case "5":
                    agency.PrintAllEmployersSortedByName();
                    break;
                case "6":
                    agency.PrintAllEmployersSortedByContactEmail();
                    break;
            }
        }

        static T SelectItem<T>(System.Collections.Generic.List<T> list, Func<T, string> displayFunc)
        {
            for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {displayFunc(list[i])}");
            Console.Write("Оберіть номер: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= list.Count) return list[idx - 1];
            return default;
        }

        static void ManageVacancies()
        {
            Console.WriteLine("\n--- КЕРУВАННЯ ВАКАНСІЯМИ ---");
            Console.WriteLine("1. Додати вакансію");
            Console.WriteLine("2. Видалити вакансію");
            Console.WriteLine("3. Змінити дані вакансії");
            Console.WriteLine("4. Переглянути конкретну вакансію");
            Console.WriteLine("5. Переглянути всі вакансії відсортовані за зарплатою (1.5)");
            Console.WriteLine("6. Переглянути всі резюме відсортовані за заголовком (1.6)");
            Console.Write("Оберіть опцію: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Назва: "); var title = Console.ReadLine();
                    Console.Write("Опис: "); var desc = Console.ReadLine();
                    Console.Write("Зарплата: "); decimal.TryParse(Console.ReadLine(), out decimal sal);
                    var emp = SelectItem(agency.GetEmployers(), e => e.CompanyName);
                    if (emp != null) { agency.AddVacancy(new Vacancy(title, desc, sal, emp)); Console.WriteLine("Додано."); }
                    else Console.WriteLine("Потрібен роботодавець.");
                    break;
                case "2":
                    var vToDel = SelectItem(agency.GetVacancies(), v => v.Title);
                    if (vToDel != null) { agency.RemoveVacancy(vToDel.Id); Console.WriteLine("Видалено."); }
                    break;
                case "3":
                    var vToUpd = SelectItem(agency.GetVacancies(), v => v.Title);
                    if (vToUpd != null)
                    {
                        Console.Write("Нова назва: "); var nTitle = Console.ReadLine();
                        Console.Write("Новий опис: "); var nDesc = Console.ReadLine();
                        Console.Write("Нова зарплата: "); decimal.TryParse(Console.ReadLine(), out decimal nSal);
                        var nEmp = SelectItem(agency.GetEmployers(), e => e.CompanyName);
                        vToUpd.Update(nTitle, nDesc, nSal, nEmp ?? vToUpd.Company);
                        Console.WriteLine("Оновлено.");
                    }
                    break;
                case "4":
                    SelectItem(agency.GetVacancies(), v => v.Title)?.Display();
                    break;
                case "5":
                    agency.PrintAllVacanciesSortedBySalary();
                    break;
                case "6":
                    agency.PrintAllResumesSortedByTitle();
                    break;
            }
        }



        static void ManageUnemployed()
        {
            Console.WriteLine("\n--- КЕРУВАННЯ БЕЗРОБІТНИМИ ТА РЕЗЮМЕ ---");
            Console.WriteLine("1. Додати безробітного");
            Console.WriteLine("2. Видалити безробітного");
            Console.WriteLine("3. Змінити дані безробітного (ім'я/прізвище)");
            Console.WriteLine("4. Змінити дані резюме безробітного");
            Console.WriteLine("5. Переглянути конкретного безробітного та його резюме");
            Console.WriteLine("6. Переглянути всіх (сортування за ім'ям - 2.5.1)");
            Console.WriteLine("7. Переглянути всіх (сортування за прізвищем - 2.5.2)");
            Console.Write("Оберіть опцію: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Ім'я: "); var fn = Console.ReadLine();
                    Console.Write("Прізвище: "); var ln = Console.ReadLine();
                    Console.Write("Заголовок резюме: "); var rt = Console.ReadLine();
                    Console.Write("Навички: "); var sk = Console.ReadLine();
                    Console.Write("Досвід: "); var ex = Console.ReadLine();
                    agency.AddUnemployed(new Unemployed(fn, ln, rt, sk, ex));
                    Console.WriteLine("Додано.");
                    break;
                case "2":
                    var uToDel = SelectItem(agency.GetUnemployed(), u => $"{u.FirstName} {u.LastName}");
                    if (uToDel != null) { agency.RemoveUnemployed(uToDel.Id); Console.WriteLine("Видалено."); }
                    break;
                case "3":
                    var uToUpd = SelectItem(agency.GetUnemployed(), u => $"{u.FirstName} {u.LastName}");
                    if (uToUpd != null)
                    {
                        Console.Write("Нове ім'я: "); var nFn = Console.ReadLine();
                        Console.Write("Нове прізвище: "); var nLn = Console.ReadLine();
                        uToUpd.Update(nFn, nLn);
                        Console.WriteLine("Оновлено.");
                    }
                    break;
                case "4":
                    var uToUpdRes = SelectItem(agency.GetUnemployed(), u => $"{u.FirstName} {u.LastName}");
                    if (uToUpdRes != null)
                    {
                        Console.Write("Новий заголовок резюме: "); var nRt = Console.ReadLine();
                        Console.Write("Нові навички: "); var nSk = Console.ReadLine();
                        Console.Write("Новий досвід: "); var nEx = Console.ReadLine();
                        uToUpdRes.UpdateResume(nRt, nSk, nEx);
                        Console.WriteLine("Резюме оновлено.");
                    }
                    break;
                case "5":
                    SelectItem(agency.GetUnemployed(), u => $"{u.FirstName} {u.LastName}")?.Display();
                    break;
                case "6":
                    agency.PrintAllUnemployedSortedByName();
                    break;
                case "7":
                    agency.PrintAllUnemployedSortedBySurname();
                    break;
            }
        }



        static void SearchMenu()
        {
            Console.Write("\nВведіть ключове слово для пошуку: ");
            var keyword = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var result = searchService.Search(keyword, agency);
                result.DisplayResults();
            }
        }

        static void SeedData()
        {
            var employer1 = new Employer("TechCorp", "hr@techcorp.com");
            var employer2 = new Employer("WebSolutions", "jobs@websolutions.net");
            agency.AddEmployer(employer1);
            agency.AddEmployer(employer2);

            agency.AddVacancy(new Vacancy("C# Developer", "Backend development using .NET 8", 4500m, employer1));
            agency.AddVacancy(new Vacancy("Frontend Developer", "React and TypeScript", 3800m, employer2));

            agency.AddUnemployed(new Unemployed("Остап", "Коваленко", "Senior C# Dev", "C#, SQL, .NET", "5 years backend"));
            agency.AddUnemployed(new Unemployed("Соломія", "Кравчук", "UI/UX Designer", "Figma, HTML, CSS", "3 years designing web apps"));
        }
    }
}
