using System;

namespace Program360
{
    public class Soccer
    {
        public static string[] getRankings(string[] matches)
        {
            string[] rankings = new string[matches.Length];
            string groupName = matches[0]; 
            string[] justMatches = new string[matches.Length - 1];
            justMatches = matches.Skip(1).ToArray();
            List<Team> leaderboard = new List<Team>();
            PopulateLeaderboard(leaderboard, matches[1], matches[2]);
            Console.WriteLine("Running...");
            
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
                
                // Update values for both teams in the match
                foreach (var team in leaderboard)
                {
                    if (team.name.Equals(aName))
                    {
                        //TODO create function for the following line
                        //UpdateTeam(team, aGoals, aPoints, bGoals);
                        // -----------
                        // This should do all the calculations updating 
                        // values b-i
                        UpdateTeam(team, aGoals, aPoints, bGoals);
                    }
                    else
                    {
                        // Could throw an exception here, the team
                        // should always be in the list
                    }

                    if (team.name.Equals(bName))
                    {
                        // same thing as above if statement
                        UpdateTeam(team, bGoals, bPoints, aGoals);
                    }
                    else
                    {
                        // Could throw an exception here, the team
                        // should always be in the list
                    }
                }
                
                Console.WriteLine(match);
                PrintLeaderboard(leaderboard);
                Console.WriteLine();
            }
            
            //TODO Convert data types into specified String 
            //    format for output
            
            
            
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
        /// <param name="firstMatch">The first match</param>
        /// <param name="secondMatch">The second match</param>
        /// <remarks>This assumes the first 2 matches always contain all 4 teams
        /// and that there will be exactly 4 teams in the group</remarks>
        private static void PopulateLeaderboard(List<Team> board, 
            string firstMatch, string secondMatch)
        {
            board.Add(new Team(firstMatch.Split('@')[0].Split('#')[0]));
            board.Add(new Team(firstMatch.Split('@')[1].Split('#')[1]));
            board.Add(new Team(secondMatch.Split('@')[0].Split('#')[0]));
            board.Add(new Team(secondMatch.Split('@')[1].Split('#')[1]));
        }
        
        /// <summary>
        /// Modifies the Team object passed in to reflect
        /// their performance in a match
        /// </summary>
        /// <param name="team">The team being updated</param>
        /// <param name="goals">The number of goals they scored</param>
        /// <param name="points">The number of points they got</param>
        /// <param name="opGoals">The number of goals the opponent scored</param>
        private static void UpdateTeam(Team team, int goals, int points, int opGoals)
        {
            // TODO this is where most of the logic goes for stat tracking
            team.points += points;
            team.gamesPlayed += 1;
            if (points == 3) { team.gamesWon += 1;}
            else if (points == 1) { team.gamesTied += 1;}
            else if (points == 0) { team.gamesLost += 1;}
            else { /** This should be an error **/}

            team.goalDiff = goals - opGoals;
            team.goalsScored = goals;
            team.goalsAgainst = opGoals;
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
            Soccer.getRankings(input);
        }
    }
}