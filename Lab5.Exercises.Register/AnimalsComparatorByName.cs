using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Register
{
    class AnimalsComparatorByName : AnimalsComparator
    {
        public override int Compare(Animal a, Animal b)
        {
            int result = a.Name.CompareTo(b.Name);
            if (result == 0)
            {
                return a.ID.CompareTo(b.ID);
            }
            return result;
        }
    }
}
