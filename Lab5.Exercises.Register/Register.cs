using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    class Register
    {
        private AnimalsContainer animals; 

        public Register()
        {                               
            animals = new AnimalsContainer();
        }

        public Register(AnimalsContainer container)
        {
            this.animals = new AnimalsContainer();
            for (int i = 0; i < container.Count; i++)
            {
                animals.Add(container.Get(i));
            }
        }

        public void Add(Animal animal)
        {
            animals.Add(animal); 
        }

        public int Count()
        {
            return this.animals.Count;
        }

        public Animal Get(int index)
        {
            return animals.Get(index);
        }

        public void Put(int index, Animal animal)
        {
            animals.Put(index, animal);
        }

        public void Insert(int index, Animal animal)
        {
            animals.Insert(index, animal);
        }

        public void Remove(Animal animal)
        {
            animals.Remove(animal);
        }

        public void RemoveAt(int index)
        {
            animals.RemoveAt(index);
        }

        public void Sort()
        {
            animals.Sort();
        }

        public void Sort(AnimalsComparator comparator)
        {
            animals.Sort(comparator);
        }

        public int CountByGender(Gender gender)
        {
            int count = 0;
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals.Get(i).Gender.Equals(gender))
                {
                    count++;
                }
            }
            return count;
        }

        public Animal FindOldestAnimal()
        {
            Animal oldest = animals.Get(0);
            for (int i = 1; i < animals.Count; i++)
            {
                if (DateTime.Compare(animals.Get(i).BirthDate, oldest.BirthDate) < 0)
                {
                    oldest = animals.Get(i);
                }
            }
            return oldest;
        }

        public Animal FindOldestAnimal(string breed)
        {
            List<Animal> filtered = FilterByBreed(breed);
            return FindOldestAnimal(filtered);
        }

        public Animal FindOldestAnimal(List<Animal> animalsList)
        {
            if (animalsList.Count == 0)
            {
                return null;
            }
            Animal oldest = animalsList[0];
            for (int i = 1; i < animalsList.Count; i++)
            {
                if (DateTime.Compare(animalsList[i].BirthDate, oldest.BirthDate) < 0)
                {
                    oldest = animalsList[i];
                }
            }
            return oldest;
        }

        public List<string> FindBreeds()
        {
            List<string> breeds = new List<string>();
            for (int i = 0; i < animals.Count; i++)
            {
                string breed = animals.Get(i).Breed;
                if (!breeds.Contains(breed))
                {
                    breeds.Add(breed);
                }
            }
            return breeds;
        }

        public List<Animal> FilterByBreed(string breed)
        {
            List<Animal> filtered = new List<Animal>();
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals.Get(i).Breed.Equals(breed))
                {
                    filtered.Add(animals.Get(i));
                }
            }
            return filtered;
        }

        public int BreedCount(string breed)
        {
            int count = 0;
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals.Get(i).Breed.Equals(breed))
                {
                    count++;
                }
            }
            return count;
        }

        public string FindMostPopularBreed(List<string> Breeds)
        {
            string mostPopular = Breeds[0];
            int maxCount = 0;

            foreach (string breed in Breeds)
            {
                int count = BreedCount(breed);
                if (count > maxCount)
                {
                    maxCount = count;
                    mostPopular = breed;
                }
            }
            return mostPopular;
        }

        private Animal FindAnimalByID(int id)
        {
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals.Get(i).ID == id)
                {
                    return animals.Get(i);
                }
            }
            return null;
        }

        public void UpdateVaccinationsInfo(List<Vaccination> Vaccinations)
        {
            foreach (Vaccination vaccination in Vaccinations)
            {
                Animal animal = FindAnimalByID(vaccination.AnimalID);

                if (animal == null)
                {
                    continue;
                }

                if (vaccination > animal.LastVaccinationDate)
                {
                    animal.LastVaccinationDate = vaccination.Date;
                }
            }
        }

        public Register FilterByVaccinationExpired()
        {
            AnimalsContainer expiredVaccinations = new AnimalsContainer();
            for (int i = 0; i < animals.Count; i++)
            {
                if (animals.Get(i).RequiresVaccination)
                {
                    expiredVaccinations.Add(animals.Get(i));
                }
            }
            return new Register(expiredVaccinations);
        }

        public bool Contains(Animal animal)
        {
            return animals.Contains(animal);
        }

        public Register Intersect(Register other)
        {
            AnimalsContainer result = animals.Intersect(other.animals);
            return new Register(result);
        }

        public int CountAggresiveDogs()
        {
            int count = 0;
            for (int i = 0; i < animals.Count; i++)
            {
                Animal animal = animals.Get(i);
                if (animal is Dog && (animal as Dog).Aggresive)
                {
                    count++;
                }
            }
            return count;
        }

    }
}
