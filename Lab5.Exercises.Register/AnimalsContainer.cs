using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    class AnimalsContainer
    {
        private Animal[] animals;
        public int Count { get; private set; }
        private int Capacity;

        public AnimalsContainer(int capacity = 16) // parameter with default value
        {
            Capacity = capacity;
            animals = new Animal[capacity];
        }

        public AnimalsContainer(List<Dog> dogs)
        {
            this.animals = new Dog[16];
            foreach (Animal animal in animals)
            {
                Add(animal);
            }
        }

        private void EnsureCapacity(int minimumCapacity)
        {
            if (minimumCapacity > Capacity)
            {
                Animal[] temp = new Animal[minimumCapacity];
                for (int i = 0; i < Count; i++)
                {
                    temp[i] = animals[i];
                }
                Capacity = minimumCapacity;
                animals = temp;
            }
        }

        public void Add(Animal animal)
        {
            if (Count == Capacity)
            {
                EnsureCapacity(Capacity * 2);
            }
            animals[Count++] = animal;
        }

        public Animal Get(int index)
        {
            return animals[index];
        }

        public void Put(int index, Animal animal)
        {
            animals[index] = animal;
        }

        public void Insert(int index, Animal animal)
        {
            if (Count == Capacity)
            {
                EnsureCapacity(Capacity * 2);
            }
            for (int i = Count; i > index; i--)
            {
                animals[i] = animals[i - 1];
            }
            animals[index] = animal;
            Count++;
        }

        public void Remove(Animal animal)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Get(i).Equals(animal))
                {
                    RemoveAt(i);
                }
            }
        }

        public void RemoveAt(int index)
        {
            for (int i = index; i < Count - 1; i++)
            {
                animals[i] = animals[i + 1];
            }
            animals[Count - 1] = null;
            Count--;
        }

        public bool Contains(Animal animal)
        {
            for (int i = 0; i < Count; i++)
            {
                if (animals[i].Equals(animal))
                {
                    return true;
                }
            }
            return false;
        }

        public void Sort()
        {
            Sort(new AnimalsComparator());
        }

        public void Sort(AnimalsComparator comparator)
        {
            bool flag = true;
            while (flag)
            {
                flag = false;
                for (int i = 0; i < this.Count - 1; i++)
                {
                    Animal a = this.animals[i];
                    Animal b = this.animals[i + 1];
                    if (comparator.Compare(a, b) > 0)
                    {
                        this.animals[i] = b;
                        this.animals[i + 1] = a;
                        flag = true;
                    }
                }
            }
        }

        public AnimalsContainer Intersect(AnimalsContainer other)
        {
            AnimalsContainer result = new AnimalsContainer();
            for (int i = 0; i < this.Count; i++)
            {
                Animal current = this.animals[i];
                if (other.Contains(current))
                {
                    result.Add(current);
                }
            }
            return result;
        }

        /*public int CountByGender(Gender gender)
        {
            int count = 0;
            for (int i = 0; i < Count; i++)
            {
                if (animals[i].Gender.Equals(gender))
                {
                    count++;
                }
            }
            return count;
        }

        public Animal FindOldestAnimal()
        {
            return FindOldestAnimal(animals);
        }

        public Animal FindOldestAnimal(string breed)
        {
            List<Animal> Filtered = FilterByBreed(breed);
            return FindOldestAnimal(Filtered);
        }

        public Animal FindOldestAnimal(List<Animal> animals)
        {
            Animal oldest = animals[0];
            for (int i = 1; i < animals.Count; i++)
            {
                if (DateTime.Compare(animals[i].BirthDate, oldest.BirthDate) < 0)
                {
                    oldest = animals[i];
                }
            }
            return oldest;
        }

        public Animal FindOldestAnimal(Animal[] animals)
        {
            Animal oldest = animals[0];
            for (int i = 1; i < Count; i++)
            {
                if (DateTime.Compare(animals[i].BirthDate, oldest.BirthDate) < 0)
                {
                    oldest = animals[i];
                }
            }
            return oldest;
        }

        public List<string> FindBreeds()
        {
            List<string> Breeds = new List<string>();
            for (int i = 0; i < Count; i++)
            {
                string breed = Get(i).Breed;
                if (!Breeds.Contains(breed))
                {
                    Breeds.Add(breed);
                }
            }
            return Breeds;
        }

        public List<Animal> FilterByBreed(string breed)
        {
            List<Animal> Filtered = new List<Animal>();
            for (int i = 0; i < Count; i++)
            {
                if (Get(i).Breed == breed)
                {
                    Filtered.Add(Get(i));
                }
            }
            return Filtered;
        }

        public int BreedCount(string breed)
        {
            int count = 0;
            foreach (Animal animals in animals)
            {
                if (animals.Breed.Equals(breed))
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

        private Animal FindAnimalByID(int ID)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Get(i).ID == ID)
                {
                    return Get(i);
                }
            }
            return null; // return nothing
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

        public AnimalsContainer FilterByVaccinationExpired()
        {
            List<Animal> expiredVaccinations = new List<Animal>();
            for (int i = 0; i < Count; i++)
            {
                if (Get(i).RequiresVaccination)
                {
                    expiredVaccinations.Add(Get(i));
                }
            }
            return new AnimalsContainer(expiredVaccinations);
        }*/

        /*public AnimalsContainer(AnimalsContainer container) : this() // shallow copy
        {
            for (int i = 0; i < container.Count; i++)
            {
                this.Add(container.Get(i));
            }
        }*/

        /*public AnimalsContainer(AnimalsContainer container) : this() // deep copy
        {
            for (int i = 0; i < container.Count; i++)
            {
                Animal originalAnimal = container.Get(i);
                Animal cloneAnimal = new Animal
                    (originalAnimal.ID,
                    originalAnimal.Name,
                    originalAnimal.Breed,
                    originalAnimal.BirthDate,
                    originalAnimal.Gender);
                {
                    cloneAnimal.LastVaccinationDate = originalAnimal.LastVaccinationDate;
                }
                this.Add(cloneAnimal);
            }
        }*/
    }
}
