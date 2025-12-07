using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Register allAnimals = InOutUtils.ReadAnimals(@"Dogs.csv");

            //allAnimals.Sort(); // sorts by breed and gender

            allAnimals.Sort(new AnimalsComparatorByName()); // sorts by name and id
            string label = "Sąrašas, išrikiuotas pagal vardą ir ID:";
            InOutUtils.PrintAnimals(label, allAnimals);

            allAnimals.Sort(new AnimalsComparatorByBirthDate()); // sorts by birthdate and id
            label = "Sąrašas, išrikiuotas pas gimimo datą ir ID:";
            InOutUtils.PrintAnimals(label, allAnimals);

            /*int aggresiveCount = allAnimals.CountAggresiveDogs();
            Console.WriteLine("Agresyvių šunų skaičius: {0}", aggresiveCount);*/

            /*Console.WriteLine("Iš viso gyvūnų: {0}", allAnimals.Count());
            Console.WriteLine("Patinų: {0}", allAnimals.CountByGender(Gender.Male));
            Console.WriteLine("Patelių: {0}", allAnimals.CountByGender(Gender.Female));
            Console.WriteLine();

            Animal oldest = allAnimals.FindOldestAnimal();
            Console.WriteLine("Seniausias gyvūnas:");
            Console.WriteLine("Vardas: {0}, Veislė: {1}, Amžius: {2}",
                    oldest.Name, oldest.Breed, oldest.Age);
            Console.WriteLine();

            List<string> breeds = allAnimals.FindBreeds();
            Console.WriteLine("Gyvūnų veislės:");
            InOutUtils.PrintBreeds(breeds);
            Console.WriteLine();

            Console.WriteLine("Kokios veislės gyvūnus atrinkti?");
            string selectedBreed = Console.ReadLine();
            List<Animal> filteredByBreed = allAnimals.FilterByBreed(selectedBreed);
            InOutUtils.PrintAnimals(filteredByBreed);

            Animal selectedBreedOldest = allAnimals.FindOldestAnimal(filteredByBreed);
            Console.WriteLine("Seniausias pasirinktos veislės gyvūnas:");
            Console.WriteLine("Vardas: {0}, Veislė: {1}, Amžius: {2}",
                selectedBreedOldest.Name, selectedBreedOldest.Breed, selectedBreedOldest.Age);
            Console.WriteLine();

            string fileName = selectedBreed + ".csv";
            InOutUtils.PrintAnimalsToCSVFile(fileName, filteredByBreed);*/

            /*List<Vaccination> VaccinationsData = InOutUtils.ReadVaccinations(@"Vaccinations.csv");
            allAnimals.UpdateVaccinationsInfo(VaccinationsData);

            Register expiredVaccinations = allAnimals.FilterByVaccinationExpired();
            InOutUtils.PrintExpiredVaccinationAnimals(expiredVaccinations);*/

            Console.ReadKey();
        }
    }
}
