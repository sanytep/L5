using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    public class Football : Player
    {
        public int YellowCard {  get; set; }

        public Football(string teamName, string name, string surname, DateTime birthDate, int gameCount, int pointCount, int yellowCard) : base(teamName, name, surname, birthDate, gameCount, pointCount)
        {
            YellowCard = yellowCard;
        }

        public override string ToString()
        {
            return base.ToString() + String.Format(" {0, 10} | {1, 10} | {2, 10} |", "-", "-", YellowCard);
        }
    }
}
