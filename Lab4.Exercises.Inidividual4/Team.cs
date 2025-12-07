using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    public class Team
    {
        public string Type {  get; set; }
        public string TeamName {  get; set; }
        public string City { get; set; }
        public string Coach { get; set; }
        public int GamesCount { get; set; }

        public Team(string type, string teamName, string city, string coach, int gamesCount)
        {
            Type = type;
            TeamName = teamName;
            City = city;
            Coach = coach;
            GamesCount = gamesCount;
        }
    }
}
