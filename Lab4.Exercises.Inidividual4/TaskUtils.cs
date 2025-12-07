using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Exercises.Inidividual4
{
    static class TaskUtils
    {
        public static double AverageTeamPoints(List<Player> players, Team team)
        {
            double sum = 0;
            int count = 0;

            foreach (Player player in players)
            {
                if (player is Basketball && team.Type == "Basketball" && player.TeamName == team.TeamName)
                {
                    sum += player.PointCount;
                    count++;
                }
                else if(player is Football && team.Type == "Football" && player.TeamName == team.TeamName)
                {
                    sum += player.PointCount;
                    count++;
                }
            }

            if (count == 0)
            {
                return 0;
            }

            return sum / count;
        }

        public static List<Player> FindBestPlayers(List<Team> teams, List<Player> players, string city)
        {
            List<Player> bestPlayers = new List<Player>();

            foreach (Team team in teams)
            {
                if (team.City == city)
                {
                    double averageTeamPoints = AverageTeamPoints(players, team);
                    foreach (Player player in players)
                    {
                        if (player.TeamName == team.TeamName && player.GameCount == team.GamesCount && player.PointCount > averageTeamPoints)
                        {
                            bestPlayers.Add(player);
                        }
                    }
                }
            }

            return bestPlayers;
        }
    }
}
