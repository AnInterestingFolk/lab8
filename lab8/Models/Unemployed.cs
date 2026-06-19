using System;

namespace lab8.Models
{
    public class Unemployed
    {
        public Guid Id { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Composition
        public Resume PersonalResume { get; private set; }

        public Unemployed(string firstName, string lastName, string resumeTitle, string skills, string experience)
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            PersonalResume = new Resume(resumeTitle, skills, experience);
        }

        public void UpdateResume(string title, string skills, string experience)
        {
            PersonalResume.Update(title, skills, experience);
        }

        public void Update(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public void Display()
        {
            Console.WriteLine($"[Безробітний] {FirstName} {LastName}");
            PersonalResume.Display();
        }
    }
}
