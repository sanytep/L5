using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    public class Player
    {
        public string TeamName { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }
        public int GameCount { get; set; }
        public int PointCount { get; set; }

        public Player(string teamName, string name, string surname, DateTime birthDate, int gameCount, int pointCount)
        {
            TeamName = teamName;
            Name = name;
            Surname = surname;
            BirthDate = birthDate;
            GameCount = gameCount;
            PointCount = pointCount;
        }

        public override string ToString()
        {
            return String.Format("| {0, -15} | {1, -10} | {2, -15} | {3, -10:yyyy-MM-dd} | {4, 10} | {5, 10} |",
                TeamName, Name, Surname, BirthDate, GameCount, PointCount);
        }
    }
}
