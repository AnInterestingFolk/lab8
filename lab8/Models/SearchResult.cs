using System.Collections.Generic;

namespace lab8.Models
{
    public class SearchResult
    {
        public string Keyword { get; set; }
        public List<object> Results { get; set; }

        public SearchResult(string keyword)
        {
            Keyword = keyword;
            Results = new List<object>();
        }

        public void DisplayResults()
        {
            System.Console.WriteLine($"\n--- Результати пошуку для '{Keyword}' ---");
            if (Results.Count == 0)
            {
                System.Console.WriteLine("Результатів не знайдено.");
            }
            else
            {
                foreach (var item in Results)
                {
                    if (item is Vacancy v) v.Display();
                    else if (item is Unemployed u) u.Display();
                    else if (item is Employer e) e.Display();
                }
            }
            System.Console.WriteLine("--------------------------------------\n");
        }
    }
}
