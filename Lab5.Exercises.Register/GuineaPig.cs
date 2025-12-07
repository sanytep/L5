using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    public class GuineaPig : Animal
    {
        public GuineaPig(int id, string name, string breed, DateTime birthDate, Gender gender) : base(id, name, breed, birthDate, gender)
        {

        }

        public override bool RequiresVaccination
        {
            get
            {
                return false;
            }
        }

        public override string ToString()
        {
            string type = "Jūrų kiaulytė";
            string aggresive = "-";
            return base.ToString() + String.Format(" {0, -14} | {1, -9} |",
                type, aggresive);
        }
    }
}
