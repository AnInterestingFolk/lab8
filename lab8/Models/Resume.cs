using System;

namespace lab8.Models
{
    public class Resume
    {
        public Gu
            Id { get; private set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Skills { get; set; }
        public string Experience { get; set; }

        public Resume(string title, string skills, string experience) 
        {
            Id = Guid.NewGuid();
            Title = title;
            CreatedAt = DateTime.Now;
            Skills = skills;
            Experience = experience;
        }

        public void Update(string title, string skills, string experience)
        {
            Title = title;
            Skills = skills;
            Experience = experience;
        }

        public void Display()
        {
            Console.WriteLine($"[Резюме] {Title} | Дата: {CreatedAt.ToShortDateString()}");
            Console.WriteLine($"  Навички: {Skills}");
            Console.WriteLine($"  Досвід: {Experience}");
        }
    }
}
