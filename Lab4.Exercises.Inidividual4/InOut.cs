using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Lab5.Exercises.Inidividual4
{
    static class InOut
    {
        public static List<Player> ReadPlayers(string fin)
        {
            List<Player> players = new List<Player>();

            string[] lines = File.ReadAllLines(fin);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                string type = values[0];
                string teamName = values[1];
                string name = values[2];
                string surname = values[3];
                DateTime birthDate = DateTime.Parse(values[4]);
                int gameCount = int.Parse(values[5]);
                int pointCount = int.Parse(values[6]);

                switch (type)
                {
                    case "BASKETBALL":
                        int rebounds = int.Parse(values[7]);
                        int assists = int.Parse(values[8]);
                        Basketball basketballPlayer = new Basketball(teamName, name, surname, birthDate, gameCount, pointCount, rebounds, assists);
                        players.Add(basketballPlayer);
                        break;
                    case "FOOTBALL":
                        int yellowCards = int.Parse(values[7]);
                        Football footballPlayer = new Football(teamName, name, surname, birthDate, gameCount, pointCount, yellowCards);
                        players.Add(footballPlayer);
                        break;
                    default:
                        break;
                }
            }
            return players;
        }

        public static List<Team> ReadTeams(string fin)
        {
            List<Team> teams = new List<Team>();
            string[] lines = File.ReadAllLines(fin);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                string type = values[0];
                string teamName = values[1];
                string city = values[2];
                string coach = values[3];
                int gamesCount = int.Parse(values[4]);
                Team team = new Team(type, teamName, city, coach, gamesCount);
                teams.Add(team);
            }
            return teams;
        }

        public static void CityPlayers(List<Player> players, string header)
        {
            const int TableWidth = 128;

            if (players.Count == 0)
            {
                Console.WriteLine("Šiame mieste nėra žaidėjų, sužaidusių visas rungtynes ir pelniusių taškų daugiau nei vidurkis.");
                return;
            }

            Console.WriteLine(header);
            Console.WriteLine(new string('-', TableWidth));
            Console.WriteLine("| {0, -15} | {1, -10} | {2, -15} | {3, -10:yyyy-MM-dd} | {4, 10} | {5, 10} | {6, 10} | {7, 10} | {8, 10} |",
                "Komanda", "Vardas", "Pavardė", "Gim. data", "Rungtynės", "Taškai", "Rebounds", "Assists", "Geltonos k");
            Console.WriteLine(new string('-', TableWidth));
            foreach (Player player in players)
            {
                Console.WriteLine(player.ToString());
            }
            Console.WriteLine(new string('-', TableWidth));
        }
    }
}
