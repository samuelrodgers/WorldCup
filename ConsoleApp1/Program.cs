using System;

namespace Program360
{
    public class Soccer
    {
        public static string[] getRankings(string[] matches)
        {

            string groupName = matches[0]; 
            string[] justMatches = new string[matches.Length - 1];
            justMatches = matches.Skip(1).ToArray();
            List<Team> leaderboard = new List<Team>();
            PopulateLeaderboard(leaderboard, justMatches);
            Console.WriteLine("Running...");
            foreach (var match in justMatches)
            {
                Console.WriteLine(match);
            }
            Console.WriteLine();
            
            // Use a function to go through a match result
            //    and store information. Example:
            // var ((aName, aGoals, aPoints), 
            //     (bName, bGoals, bPoints)) = ParseMatch(matches[4]);
            // Console.WriteLine($"{aName} scored {aGoals} goals and earned {aPoints} points");
            // Console.WriteLine($"{bName} scored {bGoals} goals and earned {bPoints} points");
            
            // Loop through each match and store information in a Team object
            foreach (var match in justMatches)
            {
                var ((aName, aGoals, aPoints), 
                    (bName, bGoals, bPoints)) = ParseMatch(match);
                
                Team teamA = leaderboard.Find(o => o.name == aName);
                Team teamB = leaderboard.Find(o => o.name == bName);
                
                UpdateTeam(ref teamA, aGoals, aPoints, bGoals);
                UpdateTeam(ref teamB, bGoals, bPoints, aGoals);
                
                Console.WriteLine(match);
                PrintLeaderboard(leaderboard);
                Console.WriteLine();
            }
            
            //TODO Convert data types into specified String 
            //    format for output

            leaderboard.Sort();
            leaderboard.Reverse();
            PrintLeaderboard(leaderboard);
            string[] rankings = new string[leaderboard.Count+1];
            rankings[0] = groupName;
            for (int i=0; i<leaderboard.Count; i++)
            {
                rankings[i+1] = $"{i+1}) " + leaderboard[i];
            }
            /*string[] rankings = new string[]{
                groupName,
                "1) " + leaderboard[0],
                "2) " + leaderboard[1],
                "3) " + leaderboard[2],
                "4) " + leaderboard[3],
            };*/
        
            return rankings;
        }
        /// <summary>
        /// Analyzes a match from its initial string form
        /// </summary>
        /// <param name="match">One unparsed item from matches string[]</param>
        /// <returns> a Tuple of two Tuples with each
        /// containing the team's information</returns>
        private static ((string aName, int aGoals, int aPoints), 
            (string bName, int bGoals, int bPoints)) ParseMatch(string match)
        {
            // Separate all the information 
            string teamA = match.Split('@')[0];
            string teamB = match.Split('@')[1];
            string aName = teamA.Split('#')[0];
            int aGoals = Convert.ToInt16(teamA.Split('#')[1]);
            string bName = teamB.Split('#')[1];
            int bGoals = Convert.ToInt16(teamB.Split('#')[0]);
            int aPoints = 0;
            int bPoints = 0;
            
            // Point Logic
            if (aGoals > bGoals)
            {
                aPoints += 3; 
            } else if (aGoals.Equals(bGoals))
            {
                aPoints += 1;
                bPoints += 1;
            } else  {
                bPoints += 3;
            }

            return ((aName, aGoals, aPoints), (bName, bGoals, bPoints));
            
        }

        /// <summary>
        /// Populates the leaderboard with names of the 4 teams of the group
        /// </summary>
        /// <param name="board">The leaderboard instance</param>
        /// <param name="matchList">The list of only matches unparsed</param>
        private static void PopulateLeaderboard(List<Team> board, 
            string[] matchList)
        {
            List<string> teamNames = new List<string>();
            
            for (int i = 0; i < matchList.Length; i++)
            {
                string teamA = matchList[i].Split('@')[0].Split('#')[0];
                string teamB = matchList[i].Split('@')[1].Split('#')[1];

                if (!teamNames.Contains(teamA))
                {
                    teamNames.Add(teamA);
                }
                if (!teamNames.Contains(teamB))
                {
                    teamNames.Add(teamB);
                }
            }

            foreach (var teamName in teamNames)
            {
                board.Add(new Team(teamName));
            }
        }
        
        /// <summary>
        /// Modifies the Team object passed in to reflect
        /// their performance in a match
        /// </summary>
        /// <param name="team">The team being updated</param>
        /// <param name="goals">The number of goals they scored</param>
        /// <param name="points">The number of points they got</param>
        /// <param name="opGoals">The number of goals the opponent scored</param>
        private static void UpdateTeam(ref Team team, int goals, int points, int opGoals)
        {
            // TODO this is where most of the logic goes for stat tracking
            team.points += points;
            team.gamesPlayed += 1;
            if (points == 3) { team.gamesWon += 1;}
            else if (points == 1) { team.gamesTied += 1;}
            else if (points == 0) { team.gamesLost += 1;}
            else { /** This should be an error **/}

            team.goalDiff += goals - opGoals;
            team.goalsScored += goals;
            team.goalsAgainst += opGoals;
            //Console.WriteLine(team);
        }

        private static void PrintLeaderboard(List<Team> board)
        {
            foreach (var team in board)
            {
                Console.WriteLine(team.ToString());
            }
        }
        
        static void Main(string[] args)
        {
            string[] input = new string[] {
                "World Cup 2010: Group A",
                "South Africa#1@1#Mexico",
                "Uruguay#0@0#France",
                "South Africa#0@3#Uruguay",
                "France#0@2#Mexico",
                "Mexico#0@1#Uruguay",
                "France#1@2#South Africa" 
            };
            string[] output= Soccer.getRankings(input);
            foreach (var stat in output)
            {
                Console.WriteLine(stat);
            }
            
        }
    }
}