using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    public class Basketball : Player
    {
        public int Rebounds { get; set; }
        public int Assists { get; set; }

        public Basketball(string teamName, string name, string surname, DateTime birthDate, int gameCount, int pointCount, int rebounds, int assists) : base(teamName, name, surname, birthDate, gameCount, pointCount)
        {
            Rebounds = rebounds;
            Assists = assists;
        }

        public override string ToString()
        {
            return base.ToString() + String.Format(" {0, 10} | {1, 10} | {2, 10} |", Rebounds, Assists, "-");
        }
    }
}
