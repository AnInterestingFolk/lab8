using System;
using System.Collections.Generic;
using System.Linq;
using lab8.Models;

namespace lab8.Services
{
    public class SearchService
    {
        // Dependency
        public SearchResult Search(string keyword, EmploymentAgency agency)
        {
            var result = new SearchResult(keyword);
            var lowerKeyword = keyword.ToLower();

            // Search among vacancies (title or description)
            foreach (var vacancy in agency.GetVacancies())
            {
                if (vacancy.Title.ToLower().Contains(lowerKeyword) || 
                    vacancy.Description.ToLower().Contains(lowerKeyword))
                {
                    result.Results.Add(vacancy);
                }
            }

            // Search among unemployed persons (name, surname, or resume skills/experience)
            foreach (var unemployed in agency.GetUnemployed())
            {
                if (unemployed.FirstName.ToLower().Contains(lowerKeyword) ||
                    unemployed.LastName.ToLower().Contains(lowerKeyword) ||
                    unemployed.PersonalResume.Title.ToLower().Contains(lowerKeyword) ||
                    unemployed.PersonalResume.Skills.ToLower().Contains(lowerKeyword) ||
                    unemployed.PersonalResume.Experience.ToLower().Contains(lowerKeyword))
                {
                    result.Results.Add(unemployed);
                }
            }

            return result;
        }
    }
}
