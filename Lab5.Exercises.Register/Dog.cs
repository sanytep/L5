using System;

namespace Lab5.Exercises.Register
{
    public class Dog : Animal
    {
        private const int VaccinationDuration = 1;

        public bool Aggresive { get; set; }

        public Dog(int id, string name, string breed, DateTime birthDate, Gender gender, bool aggresive) : base(id, name, breed, birthDate, gender)
        {
            this.Aggresive = aggresive;
        }

        public override bool RequiresVaccination
        {
            get
            {
                if (LastVaccinationDate.Equals(DateTime.MinValue))
                {
                    return true;
                }
                return LastVaccinationDate.AddYears(VaccinationDuration).CompareTo(DateTime.Now) < 0;
            }
        }

        public override string ToString()
        {
            string type = "Šuo";
            string aggresive = Aggresive ? "Taip" : "Ne";
            return base.ToString() + String.Format(" {0, -14} | {1, -9} |",
                type, aggresive);
        }
    }
}
