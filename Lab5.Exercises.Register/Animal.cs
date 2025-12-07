using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    public abstract class Animal
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Breed { get; set; }
        public DateTime BirthDate {  get; set; }
        public Gender Gender { get; set; }
        public DateTime LastVaccinationDate { get; set; }
        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - this.BirthDate.Year;
                if (this.BirthDate.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }
        public abstract bool RequiresVaccination { get; }

        public Animal(int id, string name, string breed, DateTime birthDate, Gender gender)
        {
            ID = id;
            Name = name;
            Breed = breed;
            BirthDate = birthDate;
            Gender = gender;
        }

        public override bool Equals(object other)
        {
            return this.ID == ((Animal)other).ID;
        }

        public override int GetHashCode()
        {
            return this.ID.GetHashCode();
        }

        public int CompareTo(Animal other)
        {
            int result = this.Breed.CompareTo(other.Breed);
            if (result == 0)
            {
                return this.Gender.CompareTo(other.Gender);
            }
            return result;
        }

        public override string ToString()
        {
            return String.Format("| {0, 8} | {1, -15} | {2, -15} | {3, -12:yyyy-MM-dd} | {4, -8} |",
                ID, Name, Breed, BirthDate, Gender);
        }
    }
}
