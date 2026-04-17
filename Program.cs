using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab8p1
{
    class famousPeople
    {
        public string Name { get; set; }
        public int? BirthYear { get; set; } = null;
        public int? DeathYear { get; set; } = null;
    }

    class Program
    {
        static void Main(string[] args)
        {
            IList<famousPeople> stemPeople = new List<famousPeople>()
            {
                new famousPeople() { Name= "Michael Faraday", BirthYear=1791,DeathYear=1867 },
                new famousPeople() { Name= "James Clerk Maxwell", BirthYear=1831,DeathYear=1879 },
                new famousPeople() { Name= "Marie Skłodowska Curie", BirthYear=1867,DeathYear=1934 },
                new famousPeople() { Name= "Katherine Johnson", BirthYear=1918,DeathYear=2020 },
                new famousPeople() { Name= "Jane C. Wright", BirthYear=1919,DeathYear=2013 },
                new famousPeople() { Name = "Tu YouYou", BirthYear= 1930 },
                new famousPeople() { Name = "Françoise Barré-Sinoussi", BirthYear=1947 },
                new famousPeople() { Name = "Lydia Villa-Komaroff", BirthYear=1947 },
                new famousPeople() { Name = "Mae C. Jemison", BirthYear=1956 },
                new famousPeople() { Name = "Stephen Hawking", BirthYear=1942,DeathYear=2018 },
                new famousPeople() { Name = "Tim Berners-Lee", BirthYear=1955 },
                new famousPeople() { Name = "Terence Tao", BirthYear=1975 },
                new famousPeople() { Name = "Florence Nightingale", BirthYear=1820,DeathYear=1910 },
                new famousPeople() { Name = "George Washington Carver", DeathYear=1943 },
                new famousPeople() { Name = "Frances Allen", BirthYear=1932,DeathYear=2020 },
                new famousPeople() { Name = "Bill Gates", BirthYear=1955 }
            };

            var queryA = from p in stemPeople
                         where p.BirthYear != null && p.BirthYear > 1900
                         select p;

            Console.WriteLine("A) Birth year after 1900:");
            Console.WriteLine("\n----------------------------------\n");
            foreach (var p in queryA)
                Console.WriteLine(p.Name);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");

            var queryB = from p in stemPeople
                         where p.Name.Count(c => c == 'l') == 2
                         select p;

            Console.WriteLine("B) Names with two lowercase 'l':");
            Console.WriteLine("\n----------------------------------\n");
            foreach (var p in queryB)
                Console.WriteLine(p.Name);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");

            var queryC = from p in stemPeople
                         where p.BirthYear != null && p.BirthYear > 1950
                         select p;

            int countC = queryC.Count();

            Console.WriteLine("C) Count of people born after 1950:");
            Console.WriteLine("\n----------------------------------\n");
            Console.WriteLine(countC);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");

            var queryD = from p in stemPeople
                         where p.BirthYear != null
                         where p.BirthYear >= 1920 && p.BirthYear <= 2000
                         select p;

            Console.WriteLine("D) People born between 1920 and 2000:");
            Console.WriteLine("\n----------------------------------\n");
            foreach (var p in queryD)
                Console.WriteLine(p.Name);

            int countD = queryD.Count();
            Console.WriteLine("Count: " + countD);

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");

            var queryE = from p in stemPeople
                         orderby p.BirthYear
                         select p;

            Console.WriteLine("E) Sorted by BirthYear:");
            Console.WriteLine("\n----------------------------------\n");
            foreach (var p in queryE)
                Console.WriteLine($"{p.Name} - {p.BirthYear}");

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");

            var queryF = from p in stemPeople
                         where p.DeathYear != null
                         where p.DeathYear > 1960 && p.DeathYear < 2015
                         orderby p.Name ascending
                         select p;

            Console.WriteLine("F) Death year 1960–2015 sorted by name:");
            Console.WriteLine("\n----------------------------------\n");
            foreach (var p in queryF)
                Console.WriteLine($"{p.Name} - {p.DeathYear}");

            Console.WriteLine("\n-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_\n");
            Console.WriteLine("\nDone.");
        }
    }
}