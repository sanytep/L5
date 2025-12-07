using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lab5.Exercises.Register
{
    static class InOutUtils
    {
        public const int TableWidth = 104;
        public static Register ReadAnimals(string fileName)
        {
            Register animals = new Register();
            string[] lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                string type = values[0];
                int id = int.Parse(values[1]);
                string name = values[2];
                string breed = values[3];
                DateTime birthDate = DateTime.Parse(values[4]);

                Gender gender;
                Enum.TryParse(values[5], out gender);

                switch (type)
                {
                    case "DOG":
                        bool aggresive = bool.Parse(values[6]);
                        Dog dog = new Dog(id, name, breed, birthDate, gender, aggresive);
                        animals.Add(dog);
                        break;
                    case "CAT":
                        Cat cat = new Cat(id, name, breed, birthDate, gender);
                        animals.Add(cat);
                        break;
                    case "GUINEAPIG":
                        GuineaPig guineaPig = new GuineaPig(id, name, breed, birthDate, gender);
                        animals.Add(guineaPig);
                        break;
                    default:
                        break; // unknown type
                }
            }
            return animals;
        }

        public static void PrintAnimals(string label, Register animals)
        {
            Console.WriteLine(label);
            Console.WriteLine(new string('-', TableWidth));
            Console.WriteLine("| {0, 8} | {1, -15} | {2, -15} | {3, -12} | {4, -8} | {5, -14} | {6, -9} |",
                "Reg. Nr", "Vardas", "Veislė", "Gimimo data", "Lytis", "Tipas", "Agresyvus");
            Console.WriteLine(new string('-', TableWidth));
            for (int i = 0; i < animals.Count(); i++)
            {
                Animal animal = animals.Get(i);
                Console.WriteLine(animal.ToString());
            }
            Console.WriteLine(new string('-', TableWidth) + '\n');
        }

        public static void PrintAnimals(List<Animal> animals)
        {
            Console.WriteLine(new string('-', TableWidth));
            Console.WriteLine("| {0, 8} | {1, -15} | {2, -15} | {3, -12} | {4, -8} | {5, -14} | {6, -9} |",
                "Reg. Nr", "Vardas", "Veislė", "Gimimo data", "Lytis", "Tipas", "Agresyvus");
            Console.WriteLine(new string('-', TableWidth));
            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal.ToString());
            }
            Console.WriteLine(new string('-', TableWidth));
        }

        public static void PrintBreeds(List<string> Breeds)
        {
            foreach (string breed in Breeds)
            {
                Console.WriteLine(breed);
            }
        }

        public static void PrintAnimalsToCSVFile(string fileName, List<Animal> animals)
        {
            string[] lines = new string[animals.Count + 1];
            lines[0] = String.Format("{0};{1};{2};{3};{4};{5};{6}",
                "Tipas", "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis", "Agresyvus");
            for (int i = 0; i < animals.Count; i++)
            {
                Animal animal = animals[i];
                string type = animal is Dog ? "Šuo" : (animal is Cat ? "Katė" : "Jūros kiaulytė");
                string aggresive = "-";
                if (animal is Dog)
                {
                    aggresive = (animal as Dog).Aggresive ? "Taip" : "Ne";
                }
                lines[i + 1] = String.Format("{0};{1};{2};{3};{4};{5};{6}",
                    type, animals[i].ID, animals[i].Name, animals[i].Breed, animals[i].BirthDate, animals[i].Gender, aggresive);
            }
            File.WriteAllLines(fileName, lines, Encoding.UTF8);
        }

        public static List<Vaccination> ReadVaccinations(string fileName)
        {
            List<Vaccination> Vaccinations = new List<Vaccination>();
            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                string[] Values = line.Split(';');
                int id = int.Parse(Values[0]);
                DateTime vaccinationDate = DateTime.Parse(Values[1]);

                Vaccination vaccination = new Vaccination(id, vaccinationDate);
                Vaccinations.Add(vaccination);
            }
            return Vaccinations;
        }

        public static void PrintExpiredVaccinationAnimals(Register expiredVaccinations)
        {
            if (expiredVaccinations != null)
            {
                Console.WriteLine("Gyvūnai, kurie yra neskiepyti arba kurių skiepo galiojimas laikas yra pasibaigęs:");
                Console.WriteLine(new string('-', TableWidth));
                Console.WriteLine("| {0, 8} | {1, -15} | {2, -15} | {3, -12} | {4, -8} | {5, -14} | {6, -9} |",
                "Reg. Nr", "Vardas", "Veislė", "Gimimo data", "Lytis", "Tipas", "Agresyvus");
                Console.WriteLine(new string('-', TableWidth));
                for (int i = 0; i < expiredVaccinations.Count(); i++)
                {
                    Animal animal = expiredVaccinations.Get(i);
                    Console.WriteLine(animal.ToString());
                }
                Console.WriteLine(new string('-', TableWidth) + '\n');
            }
            else
            {
                Console.WriteLine("Nėra neskiepytų gyvūnų.");
            }
        }
    }
}
