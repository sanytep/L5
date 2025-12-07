using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string CFd1 = "Players.txt";
            const string CFd2 = "Teams.txt";

            Console.OutputEncoding = Encoding.UTF8;

            List<Player> players = InOut.ReadPlayers(CFd1);
            List<Team> teams = InOut.ReadTeams(CFd2);

            Console.WriteLine("Nurodykite miestą, kurio žaidėjus reikia atrinkti");
            string city = Console.ReadLine();

            List<Player> bestCityPlayers = TaskUtils.FindBestPlayers(teams, players, city);
            string header = $"{city} miesto komandų žaidėjai, dalyvavę visose rungtynėse ir pelnę taškų daugiau nei vidurkis:";
            InOut.CityPlayers(bestCityPlayers, header);
            
        }
    }
}
